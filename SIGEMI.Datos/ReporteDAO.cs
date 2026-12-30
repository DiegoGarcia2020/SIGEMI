using System.Data;
using Microsoft.Data.SqlClient;
using SIGEMI.Entidades.DTO;

namespace SIGEMI.Datos;

/// <summary>Consultas del panel y de los reportes. Los totales los calcula la base (A9, F11 a F14 y V02).</summary>
public class ReporteDAO(ConexionBD conexion)
{
    private readonly ConexionBD _conexion = conexion;

    public PanelDTO ObtenerPanel(DateOnly fecha)
    {
        const string Sql = """
            SELECT numero_ventas, total_vendido, total_efectivo, total_transferencia, ganancia, productos_vendidos,
                   productos_stock_bajo, solicitudes_pendientes
              FROM dbo.fn_panel_del_dia(@fecha);
            """;
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@fecha", SqlDbType.Date, fecha);
        using SqlDataReader lector = comando.ExecuteReader();
        lector.Read();
        return new PanelDTO
        {
            NumeroVentas = lector.GetInt32("numero_ventas"),
            TotalVendido = lector.GetDecimal("total_vendido"),
            TotalEfectivo = lector.GetDecimal("total_efectivo"),
            TotalTransferencia = lector.GetDecimal("total_transferencia"),
            Ganancia = lector.GetDecimal("ganancia"),
            ProductosVendidos = lector.GetInt32("productos_vendidos"),
            ProductosStockBajo = lector.GetInt32("productos_stock_bajo"),
            SolicitudesPendientes = lector.GetInt32("solicitudes_pendientes")
        };
    }

    public List<VentasDelDiaDTO> ObtenerVentas(DateOnly desde, DateOnly hasta)
    {
        const string Sql = """
            SELECT fecha, numero_ventas, total_efectivo, total_transferencia, total_vendido, ganancia
              FROM dbo.fn_reporte_ventas(@desde, @hasta)
             ORDER BY fecha;
            """;
        var filas = new List<VentasDelDiaDTO>();
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        AgregarPeriodo(comando, desde, hasta);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            filas.Add(new VentasDelDiaDTO
            {
                Fecha = DateOnly.FromDateTime(lector.GetDateTime("fecha")),
                NumeroVentas = lector.GetInt32("numero_ventas"),
                TotalEfectivo = lector.GetDecimal("total_efectivo"),
                TotalTransferencia = lector.GetDecimal("total_transferencia"),
                TotalVendido = lector.GetDecimal("total_vendido"),
                Ganancia = lector.GetDecimal("ganancia")
            });
        }
        return filas;
    }

    public List<ProductoVendidoDTO> ObtenerMasVendidos(DateOnly desde, DateOnly hasta, int limite)
    {
        const string Sql = """
            SELECT codigo_barras, nombre_producto, unidades_vendidas, total_vendido, ganancia
              FROM dbo.fn_productos_mas_vendidos(@desde, @hasta, @limite)
             ORDER BY unidades_vendidas DESC, total_vendido DESC, id_producto;
            """;
        var filas = new List<ProductoVendidoDTO>();
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        AgregarPeriodo(comando, desde, hasta);
        comando.Agregar("@limite", SqlDbType.Int, limite);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            filas.Add(new ProductoVendidoDTO
            {
                CodigoBarras = lector.GetString("codigo_barras"),
                NombreProducto = lector.GetString("nombre_producto"),
                UnidadesVendidas = lector.GetInt32("unidades_vendidas"),
                TotalVendido = lector.GetDecimal("total_vendido"),
                Ganancia = lector.GetDecimal("ganancia")
            });
        }
        return filas;
    }

    public List<LineaInventarioDTO> ObtenerInventario()
    {
        const string Sql = """
            SELECT i.codigo_barras, i.nombre_producto, i.nombre_categoria, i.stock, i.stock_minimo, i.costo,
                   i.valor_inventario, i.stock_bajo, p.activo
              FROM dbo.vw_inventario i
              JOIN dbo.producto p ON p.id_producto = i.id_producto
             ORDER BY i.nombre_categoria, i.nombre_producto;
            """;
        var filas = new List<LineaInventarioDTO>();
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            filas.Add(new LineaInventarioDTO
            {
                CodigoBarras = lector.GetString("codigo_barras"),
                NombreProducto = lector.GetString("nombre_producto"),
                NombreCategoria = lector.GetString("nombre_categoria"),
                Stock = lector.GetInt32("stock"),
                StockMinimo = lector.GetInt32("stock_minimo"),
                Costo = lector.GetDecimal("costo"),
                ValorInventario = lector.GetDecimal("valor_inventario"),
                StockBajo = lector.GetBoolean("stock_bajo"),
                Activo = lector.GetBoolean("activo")
            });
        }
        return filas;
    }

    public List<BajaDTO> ObtenerBajas(DateOnly desde, DateOnly hasta)
    {
        const string Sql = """
            SELECT fecha_movimiento, nombre_producto, cantidad, motivo, usuario
              FROM dbo.fn_reporte_bajas(@desde, @hasta)
             ORDER BY fecha_movimiento;
            """;
        var filas = new List<BajaDTO>();
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        AgregarPeriodo(comando, desde, hasta);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            filas.Add(new BajaDTO
            {
                FechaMovimiento = lector.GetDateTime("fecha_movimiento"),
                NombreProducto = lector.GetString("nombre_producto"),
                Cantidad = lector.GetInt32("cantidad"),
                Motivo = lector.GetString("motivo"),
                Usuario = lector.GetString("usuario")
            });
        }
        return filas;
    }

    private static void AgregarPeriodo(SqlCommand comando, DateOnly desde, DateOnly hasta)
    {
        comando.Agregar("@desde", SqlDbType.Date, desde);
        comando.Agregar("@hasta", SqlDbType.Date, hasta);
    }
}
