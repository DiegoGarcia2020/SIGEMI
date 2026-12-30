using System.Data;
using Microsoft.Data.SqlClient;
using SIGEMI.Entidades;

namespace SIGEMI.Datos;

/// <summary>Ventas y sus líneas (D6).</summary>
public class VentaDAO(ConexionBD conexion)
{
    private const string Cabecera = """
        SELECT v.id_venta, v.id_caja, v.fecha_venta, v.total_venta, v.forma_pago, v.monto_recibido,
               v.referencia_transferencia, v.transferencia_confirmada, v.estado_venta, v.motivo_anulacion,
               v.fecha_anulacion, u.id_usuario, u.nombre_completo
          FROM dbo.venta v
          JOIN dbo.usuario u ON u.id_usuario = v.id_usuario_venta
        """;

    private readonly ConexionBD _conexion = conexion;

    /// <summary>Venta con sus líneas. Con tx nulo abre su propia conexión.</summary>
    public Venta? Obtener(int idVenta, SqlTransaction? tx)
    {
        using SqlConnection? propia = tx is null ? _conexion.Abrir() : null;
        SqlConnection conexion = propia ?? tx!.Connection;
        Venta? venta = ObtenerCabecera(idVenta, conexion, tx);
        if (venta is not null)
        {
            CargarDetalles(venta, conexion, tx);
        }
        return venta;
    }

    public List<Venta> ListarPorCaja(int idCaja)
    {
        const string Sql = Cabecera + " WHERE v.id_caja = @id_caja ORDER BY v.fecha_venta DESC, v.id_venta DESC;";
        var ventas = new List<Venta>();
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@id_caja", SqlDbType.Int, idCaja);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            ventas.Add(Leer(lector));
        }
        return ventas;
    }

    /// <summary>Guarda la venta y sus líneas con el procedimiento PA1 del A9.</summary>
    public int Registrar(Venta venta, SqlTransaction tx)
    {
        var lineas = new DataTable();
        lineas.Columns.Add("id_producto", typeof(int));
        lineas.Columns.Add("cantidad", typeof(int));
        lineas.Columns.Add("precio_unitario", typeof(decimal));
        lineas.Columns.Add("costo_unitario", typeof(decimal));
        foreach (DetalleVenta detalle in venta.Detalles)
        {
            lineas.Rows.Add(detalle.Producto.IdProducto, detalle.Cantidad, detalle.PrecioUnitario,
                detalle.CostoUnitario);
        }

        using var comando = new SqlCommand("dbo.usp_venta_registrar", tx.Connection, tx);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Agregar("@id_caja", SqlDbType.Int, venta.Caja.IdCaja);
        comando.Agregar("@id_usuario", SqlDbType.Int, venta.UsuarioVenta.IdUsuario);
        comando.AgregarMonto("@total_venta", venta.TotalVenta);
        comando.Agregar("@forma_pago", SqlDbType.VarChar, venta.FormaPago.ToString());
        comando.AgregarMonto("@monto_recibido", venta.MontoRecibido);
        comando.Agregar("@referencia_transferencia", SqlDbType.VarChar, venta.ReferenciaTransferencia);
        comando.Agregar("@transferencia_confirmada", SqlDbType.Bit, venta.TransferenciaConfirmada);
        comando.AgregarTabla("@lineas", "dbo.tipo_linea_venta", lineas);
        SqlParameter idVenta = comando.AgregarSalida("@id_venta", SqlDbType.Int);
        comando.ExecuteNonQuery();
        return (int)idVenta.Value;
    }

    /// <summary>Marca la venta como anulada con el procedimiento PA2 del A9.</summary>
    public void Anular(int idVenta, int idUsuario, string motivo, SqlTransaction tx)
    {
        using var comando = new SqlCommand("dbo.usp_venta_anular", tx.Connection, tx);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Agregar("@id_venta", SqlDbType.Int, idVenta);
        comando.Agregar("@id_usuario", SqlDbType.Int, idUsuario);
        comando.Agregar("@motivo", SqlDbType.NVarChar, motivo);
        comando.ExecuteNonQuery();
    }

    private static Venta? ObtenerCabecera(int idVenta, SqlConnection conexion, SqlTransaction? tx)
    {
        const string Sql = Cabecera + " WHERE v.id_venta = @id_venta;";
        using var comando = new SqlCommand(Sql, conexion, tx);
        comando.Agregar("@id_venta", SqlDbType.Int, idVenta);
        using SqlDataReader lector = comando.ExecuteReader();
        return lector.Read() ? Leer(lector) : null;
    }

    private static void CargarDetalles(Venta venta, SqlConnection conexion, SqlTransaction? tx)
    {
        const string Sql = """
            SELECT d.id_detalle_venta, d.id_producto, p.nombre_producto, d.cantidad, d.precio_unitario, d.costo_unitario
              FROM dbo.detalle_venta d
              JOIN dbo.producto p ON p.id_producto = d.id_producto
             WHERE d.id_venta = @id_venta
             ORDER BY d.id_detalle_venta;
            """;
        using var comando = new SqlCommand(Sql, conexion, tx);
        comando.Agregar("@id_venta", SqlDbType.Int, venta.IdVenta);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            venta.AgregarDetalle(new DetalleVenta
            {
                IdDetalleVenta = lector.GetInt32("id_detalle_venta"),
                Producto = new Producto
                {
                    IdProducto = lector.GetInt32("id_producto"),
                    NombreProducto = lector.GetString("nombre_producto")
                },
                Cantidad = lector.GetInt32("cantidad"),
                PrecioUnitario = lector.GetDecimal("precio_unitario"),
                CostoUnitario = lector.GetDecimal("costo_unitario")
            });
        }
    }

    private static Venta Leer(SqlDataReader lector) => new()
    {
        IdVenta = lector.GetInt32("id_venta"),
        FechaVenta = lector.GetDateTime("fecha_venta"),
        TotalVenta = lector.GetDecimal("total_venta"),
        FormaPago = lector.Valor<FormaPago>("forma_pago"),
        MontoRecibido = lector.MontoONulo("monto_recibido"),
        ReferenciaTransferencia = lector.TextoONulo("referencia_transferencia"),
        TransferenciaConfirmada = lector.GetBoolean("transferencia_confirmada"),
        EstadoVenta = lector.Valor<EstadoVenta>("estado_venta"),
        MotivoAnulacion = lector.TextoONulo("motivo_anulacion"),
        FechaAnulacion = lector.FechaONula("fecha_anulacion"),
        Caja = new Caja { IdCaja = lector.GetInt32("id_caja") },
        UsuarioVenta = new Usuario
        {
            IdUsuario = lector.GetInt32("id_usuario"),
            NombreCompleto = lector.GetString("nombre_completo")
        }
    };
}
