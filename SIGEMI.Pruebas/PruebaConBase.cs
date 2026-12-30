using SIGEMI.Datos;
using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;
using SIGEMI.Negocio;

namespace SIGEMI.Pruebas;

/// <summary>Deja la base limpia, con un administrador y un cajero, y ofrece atajos para crear datos.</summary>
public abstract class PruebaConBase
{
    protected const string Contrasena = "Prueba2026";

    private static readonly string _hash = CrearHash();

    protected SesionActual Sesion { get; } = new();
    protected Usuario Administrador { get; private set; } = null!;
    protected Usuario Cajero { get; private set; } = null!;
    protected static ConexionBD Conexion => BaseDePruebas.Conexion;

    protected CatalogoService Catalogo => new(Sesion, Conexion);
    protected InventarioService Inventario => new(Sesion, Conexion);
    protected VentaService Ventas => new(Sesion, Conexion);
    protected CajaService Cajas => new(Sesion, Conexion, new RespaldoService(Sesion, Conexion, CarpetaUsb));

    protected static string CarpetaUsb => Path.Combine(BaseDePruebas.Carpeta, "usb");

    [TestInitialize]
    public void PrepararBase()
    {
        BaseDePruebas.Restaurar();
        Administrador = CrearUsuario("jefa", NombreRol.ADMINISTRADOR);
        Cajero = CrearUsuario("cajero", NombreRol.CAJERO);
        Sesion.Iniciar(Administrador);
    }

    /// <summary>Crea un producto y le pone stock con un ingreso. Devuelve su id.</summary>
    protected int CrearProducto(string nombre, decimal costo, decimal precio, int stock)
    {
        int id = CrearProductoSinStock(nombre, costo, precio);
        if (stock > 0)
        {
            Ingresar($"F-{nombre}", id, stock, costo);
        }
        return id;
    }

    protected int CrearProductoSinStock(string nombre, decimal costo, decimal precio, int? idPaquete = null,
        int? unidades = null)
    {
        Catalogo.GuardarProducto(new Producto
        {
            CodigoBarras = "C-" + nombre,
            NombreProducto = nombre,
            Costo = costo,
            PrecioVenta = precio,
            StockMinimo = 5,
            Categoria = new Categoria { IdCategoria = 1 },
            ProductoPaquete = idPaquete is int paquete ? new Producto { IdProducto = paquete } : null,
            UnidadesPorPaquete = unidades
        });
        return Catalogo.BuscarPorCodigo("C-" + nombre)!.IdProducto;
    }

    protected int Ingresar(string factura, int idProducto, int cantidad, decimal costo) =>
        Inventario.RegistrarIngreso(new DatosIngresoDTO
        {
            IdProveedor = ObtenerProveedor(),
            NumeroFactura = factura,
            FechaFactura = DateOnly.FromDateTime(DateTime.Today),
            TotalIngreso = cantidad * costo,
            Lineas = [new LineaIngresoDTO { IdProducto = idProducto, Cantidad = cantidad, CostoUnitario = costo }]
        });

    protected TicketDTO Vender(int idProducto, int cantidad, decimal recibido) =>
        Ventas.ConfirmarVenta(new DatosVentaDTO
        {
            FormaPago = FormaPago.EFECTIVO,
            MontoRecibido = recibido,
            Lineas = [new LineaVentaDTO { IdProducto = idProducto, Cantidad = cantidad }]
        });

    protected static int Stock(int idProducto) =>
        BaseDePruebas.Consultar<int>($"SELECT stock FROM dbo.producto WHERE id_producto = {idProducto};");

    protected static decimal Costo(int idProducto) =>
        BaseDePruebas.Consultar<decimal>($"SELECT costo FROM dbo.producto WHERE id_producto = {idProducto};");

    protected static int Contar(string tabla) => BaseDePruebas.Consultar<int>($"SELECT COUNT(*) FROM dbo.{tabla};");

    protected static ReglaNegocioException Rechaza(Action operacion) =>
        Assert.ThrowsExactly<ReglaNegocioException>(operacion);

    private int ObtenerProveedor()
    {
        if (Inventario.ListarProveedores().Count == 0)
        {
            Inventario.GuardarProveedor(new Proveedor { NombreProveedor = "Proveedor de prueba" });
        }
        return Inventario.ListarProveedores()[0].IdProveedor;
    }

    private static Usuario CrearUsuario(string nombre, NombreRol rol)
    {
        var usuario = new Usuario
        {
            NombreUsuario = nombre,
            NombreCompleto = "Persona " + nombre,
            ContrasenaHash = _hash,
            Rol = new Rol { NombreRol = rol }
        };
        usuario.IdUsuario = new UsuarioDAO(Conexion).Insertar(usuario);
        return usuario;
    }

    private static string CrearHash()
    {
        var usuario = new Usuario();
        usuario.EstablecerContrasena(Contrasena);
        return usuario.ContrasenaHash;
    }
}
