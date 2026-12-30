using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using SIGEMI.Entidades;

namespace SIGEMI.Datos;

/// <summary>Abre las conexiones y convierte los errores de SQL Server en mensajes para el usuario.</summary>
public class ConexionBD(Configuracion configuracion)
{
    private const string CuentaApp = "sigemi_app";
    private const string CuentaAdmin = "sigemi_admin";
    private const string MensajeGeneral = "No se pudo completar la operación. No se guardó ningún cambio.";
    private const string MensajeSinConexion =
        "No se pudo conectar con la base de datos. Revise que el servicio de SQL Server esté iniciado.";

    // 547: CHECK o clave foránea. 2601 y 2627: valor repetido. El texto del error trae el nombre de la restricción
    private static readonly Dictionary<string, string> _restricciones = new()
    {
        ["ak_nombre_usuario"] = "Ya existe un usuario con ese nombre de usuario.",
        ["ak_nombre_categoria"] = "Ya existe una categoría con ese nombre.",
        ["ak_codigo_barras"] = "Ya existe un producto con ese código.",
        ["ak_factura_proveedor"] = "Esa factura del proveedor ya está registrada.",
        ["ux_caja_una_abierta"] = "Ya hay una caja abierta.",
        ["ck_producto_stock"] = "No hay stock suficiente.",
        ["ck_producto_precio"] = "El precio de venta debe ser mayor que 0.",
        ["ck_producto_no_es_su_paquete"] = "Un producto no puede ser su propio paquete.",
        ["ck_producto_unidades"] = "Un producto suelto necesita su paquete y más de 1 unidad por paquete.",
        ["ck_proveedor_telefono"] = "El teléfono debe tener entre 7 y 15 números.",
        ["ck_proveedor_ruc"] = "El RUC debe tener 13 números.",
        ["ck_ingreso_fecha_factura"] = "La fecha de la factura no puede ser posterior a hoy."
    };

    // Errores propios del A9 (THROW 51001 a 51015) y los de respaldar o restaurar (3201 en adelante)
    private static readonly Dictionary<int, string> _reglas = new()
    {
        [51001] = "Ese registro no se borra: se desactiva o se anula.",
        [51002] = "Ya está anulado y no se puede modificar.",
        [51004] = "La caja no está abierta.",
        [51005] = "Solo un administrador activo puede anular ventas.",
        [51007] = "La caja ya está cerrada.",
        [51009] = "Agregue al menos un producto.",
        [51010] = "El total no coincide con la suma de los productos.",
        [51012] = "El paquete elegido no es válido: un producto suelto no puede ser paquete de otro.",
        [51013] = "Es el último administrador activo: no se puede desactivar ni cambiar de rol.",
        [51014] = "El paquete o el producto suelto no corresponden a la apertura.",
        [3201] = "SQL Server no pudo abrir el archivo de respaldo. Revise la carpeta y sus permisos.",
        [3189] = "El archivo de respaldo está dañado. Elija otro.",
        [3187] = "El archivo de respaldo no se puede comprobar. Elija uno generado por SIGEMI.",
        [3203] = "El archivo de respaldo está dañado. Elija otro.",
        [3241] = "El archivo elegido no es un respaldo válido.",
        [3254] = "El archivo elegido no es un respaldo válido."
    };

    // Errores de red, de inicio de sesión y de base que no existe
    private static readonly HashSet<int> _sinConexion = [-1, 2, 26, 53, 233, 4060, 10061, 18456];

    public Configuracion Configuracion { get; } = configuracion;

    /// <summary>Conexión diaria, con la cuenta sigemi_app, sin permiso para borrar ni cambiar la estructura.</summary>
    public SqlConnection Abrir() =>
        Abrir(Configuracion.BaseDatos, CuentaApp, Configuracion.ClaveAppCifrada);

    /// <summary>Conexión a master con la cuenta sigemi_admin, solo para respaldar y restaurar (DA-06).</summary>
    public SqlConnection AbrirComoAdministrador() =>
        Abrir("master", CuentaAdmin, Configuracion.ClaveAdminCifrada);

    public static ReglaNegocioException Traducir(SqlException error)
    {
        if (_reglas.TryGetValue(error.Number, out string? regla))
        {
            return new ReglaNegocioException(regla, error);
        }
        if (error.Number is 547 or 2601 or 2627)
        {
            string? mensaje = _restricciones.FirstOrDefault(r => error.Message.Contains(r.Key)).Value;
            if (mensaje is not null)
            {
                return new ReglaNegocioException(mensaje, error);
            }
        }

        Registro.Escribir($"Error {error.Number} de SQL Server", error);
        return new ReglaNegocioException(
            _sinConexion.Contains(error.Number) ? MensajeSinConexion : MensajeGeneral, error);
    }

    private SqlConnection Abrir(string baseDatos, string cuenta, string claveCifrada)
    {
        var datos = new SqlConnectionStringBuilder
        {
            DataSource = Configuracion.Servidor,
            InitialCatalog = baseDatos,
            UserID = cuenta,
            Password = Descifrar(claveCifrada),
            TrustServerCertificate = true,
            ConnectTimeout = 10,
            ApplicationName = "SIGEMI"
        };
        var conexion = new SqlConnection(datos.ConnectionString);
        try
        {
            conexion.Open();
            return conexion;
        }
        catch (SqlException error)
        {
            conexion.Dispose();
            throw Traducir(error);
        }
    }

    // Las claves se cifran para esta computadora con DPAPI (DA-06): en otra no se pueden leer
    private static string Descifrar(string claveCifrada)
    {
        try
        {
            byte[] clave = ProtectedData.Unprotect(
                Convert.FromBase64String(claveCifrada), null, DataProtectionScope.LocalMachine);
            return Encoding.UTF8.GetString(clave);
        }
        catch (Exception error) when (error is CryptographicException or FormatException)
        {
            throw new ReglaNegocioException(
                "Las claves de configuracion.json no son de esta computadora. Vuelva a configurar SIGEMI.", error);
        }
    }
}
