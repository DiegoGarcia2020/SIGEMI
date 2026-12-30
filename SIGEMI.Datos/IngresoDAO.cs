using System.Data;
using Microsoft.Data.SqlClient;
using SIGEMI.Entidades;

namespace SIGEMI.Datos;

/// <summary>Ingresos de mercadería y sus líneas (D4).</summary>
public class IngresoDAO(ConexionBD conexion)
{
    private readonly ConexionBD _conexion = conexion;

    public bool ExisteFactura(int idProveedor, string numeroFactura)
    {
        const string Sql = """
            SELECT COUNT(*)
              FROM dbo.ingreso
             WHERE id_proveedor = @id_proveedor
               AND numero_factura = @numero_factura;
            """;
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@id_proveedor", SqlDbType.Int, idProveedor);
        comando.Agregar("@numero_factura", SqlDbType.VarChar, numeroFactura);
        return (int)comando.ExecuteScalar() > 0;
    }

    public List<Ingreso> ListarPorPeriodo(DateOnly desde, DateOnly hasta)
    {
        const string Sql = """
            SELECT i.id_ingreso, i.numero_factura, i.fecha_factura, i.fecha_registro, i.total_ingreso,
                   i.estado_ingreso, i.motivo_anulacion, p.id_proveedor, p.nombre_proveedor
              FROM dbo.ingreso i
              JOIN dbo.proveedor p ON p.id_proveedor = i.id_proveedor
             WHERE i.fecha_registro >= @desde
               AND i.fecha_registro < DATEADD(DAY, 1, @hasta)
             ORDER BY i.fecha_registro DESC, i.id_ingreso DESC;
            """;
        var ingresos = new List<Ingreso>();
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@desde", SqlDbType.Date, desde);
        comando.Agregar("@hasta", SqlDbType.Date, hasta);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            ingresos.Add(new Ingreso
            {
                IdIngreso = lector.GetInt32("id_ingreso"),
                NumeroFactura = lector.GetString("numero_factura"),
                FechaFactura = DateOnly.FromDateTime(lector.GetDateTime("fecha_factura")),
                FechaRegistro = lector.GetDateTime("fecha_registro"),
                TotalIngreso = lector.GetDecimal("total_ingreso"),
                EstadoIngreso = lector.Valor<EstadoIngreso>("estado_ingreso"),
                MotivoAnulacion = lector.TextoONulo("motivo_anulacion"),
                Proveedor = new Proveedor
                {
                    IdProveedor = lector.GetInt32("id_proveedor"),
                    NombreProveedor = lector.GetString("nombre_proveedor")
                }
            });
        }
        return ingresos;
    }

    public Ingreso? Obtener(int idIngreso, SqlTransaction tx)
    {
        const string Sql = """
            SELECT i.numero_factura, i.estado_ingreso, d.id_producto, d.cantidad, d.costo_unitario, d.costo_anterior
              FROM dbo.ingreso i
              JOIN dbo.detalle_ingreso d ON d.id_ingreso = i.id_ingreso
             WHERE i.id_ingreso = @id_ingreso;
            """;
        using var comando = new SqlCommand(Sql, tx.Connection, tx);
        comando.Agregar("@id_ingreso", SqlDbType.Int, idIngreso);
        using SqlDataReader lector = comando.ExecuteReader();
        Ingreso? ingreso = null;
        while (lector.Read())
        {
            ingreso ??= new Ingreso
            {
                IdIngreso = idIngreso,
                NumeroFactura = lector.GetString("numero_factura"),
                EstadoIngreso = lector.Valor<EstadoIngreso>("estado_ingreso")
            };
            ingreso.AgregarDetalle(new DetalleIngreso
            {
                Producto = new Producto { IdProducto = lector.GetInt32("id_producto") },
                Cantidad = lector.GetInt32("cantidad"),
                CostoUnitario = lector.GetDecimal("costo_unitario"),
                CostoAnterior = lector.GetDecimal("costo_anterior")
            });
        }
        return ingreso;
    }

    /// <summary>Guarda la factura y sus líneas con el procedimiento PA3 del A9.</summary>
    public int Registrar(Ingreso ingreso, SqlTransaction tx)
    {
        var lineas = new DataTable();
        lineas.Columns.Add("id_producto", typeof(int));
        lineas.Columns.Add("cantidad", typeof(int));
        lineas.Columns.Add("costo_unitario", typeof(decimal));
        lineas.Columns.Add("costo_anterior", typeof(decimal));
        foreach (DetalleIngreso detalle in ingreso.Detalles)
        {
            lineas.Rows.Add(detalle.Producto.IdProducto, detalle.Cantidad, detalle.CostoUnitario,
                detalle.CostoAnterior);
        }

        using var comando = new SqlCommand("dbo.usp_ingreso_registrar", tx.Connection, tx);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Agregar("@id_proveedor", SqlDbType.Int, ingreso.Proveedor.IdProveedor);
        comando.Agregar("@id_usuario", SqlDbType.Int, ingreso.UsuarioRegistro.IdUsuario);
        comando.Agregar("@numero_factura", SqlDbType.VarChar, ingreso.NumeroFactura);
        comando.Agregar("@fecha_factura", SqlDbType.Date, ingreso.FechaFactura);
        comando.AgregarMonto("@total_ingreso", ingreso.TotalIngreso);
        comando.AgregarTabla("@lineas", "dbo.tipo_linea_ingreso", lineas);
        SqlParameter idIngreso = comando.AgregarSalida("@id_ingreso", SqlDbType.Int);
        comando.ExecuteNonQuery();
        return (int)idIngreso.Value;
    }

    /// <summary>Marca el ingreso como anulado con el procedimiento PA4 del A9.</summary>
    public void Anular(int idIngreso, string motivo, SqlTransaction tx)
    {
        using var comando = new SqlCommand("dbo.usp_ingreso_anular", tx.Connection, tx);
        comando.CommandType = CommandType.StoredProcedure;
        comando.Agregar("@id_ingreso", SqlDbType.Int, idIngreso);
        comando.Agregar("@motivo", SqlDbType.NVarChar, motivo);
        comando.ExecuteNonQuery();
    }

    /// <summary>
    /// Costo que debe quedar en el producto, o nulo si no cambia. Se llama con el ingreso ya anulado.
    /// Si hay un ingreso vigente posterior, el costo es de ese y no se toca (A9, sección 4 de las pruebas).
    /// </summary>
    public decimal? CostoARestaurar(int idProducto, int idIngreso, SqlTransaction tx)
    {
        const string Sql = """
            SELECT TOP (1) d.costo_anterior
              FROM dbo.detalle_ingreso d
              JOIN dbo.ingreso i ON i.id_ingreso = d.id_ingreso
             WHERE d.id_producto = @id_producto
               AND NOT EXISTS (
                   SELECT 1
                     FROM dbo.detalle_ingreso d2
                     JOIN dbo.ingreso i2 ON i2.id_ingreso = d2.id_ingreso
                    WHERE d2.id_producto = @id_producto
                      AND i2.estado_ingreso = 'REGISTRADO'
                      AND (i2.fecha_registro > i.fecha_registro
                           OR (i2.fecha_registro = i.fecha_registro AND i2.id_ingreso >= i.id_ingreso)))
               AND NOT EXISTS (
                   SELECT 1
                     FROM dbo.detalle_ingreso d3
                     JOIN dbo.ingreso i3 ON i3.id_ingreso = d3.id_ingreso
                     JOIN dbo.ingreso a ON a.id_ingreso = @id_ingreso
                    WHERE d3.id_producto = @id_producto
                      AND i3.estado_ingreso = 'REGISTRADO'
                      AND (i3.fecha_registro > a.fecha_registro
                           OR (i3.fecha_registro = a.fecha_registro AND i3.id_ingreso > a.id_ingreso)))
             ORDER BY i.fecha_registro, i.id_ingreso;
            """;
        using var comando = new SqlCommand(Sql, tx.Connection, tx);
        comando.Agregar("@id_producto", SqlDbType.Int, idProducto);
        comando.Agregar("@id_ingreso", SqlDbType.Int, idIngreso);
        return comando.ExecuteScalar() as decimal?;
    }
}
