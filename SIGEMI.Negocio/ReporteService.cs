using SIGEMI.Datos;
using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;

namespace SIGEMI.Negocio;

/// <summary>Panel del día y reportes, solo para el Administrador (RF-24 a RF-27).</summary>
public class ReporteService(SesionActual sesion, ConexionBD conexion)
{
    private const int LimiteMasVendidos = 10;

    private readonly SesionActual _sesion = sesion;
    private readonly ReporteDAO _reporteDAO = new(conexion);
    private readonly PdfService _pdfService = new(conexion.Configuracion);

    public ReporteService(SesionActual sesion) : this(sesion, new ConexionBD(Configuracion.Cargar()))
    {
    }

    /// <summary>Datos del día para la pantalla principal (RF-24).</summary>
    public PanelDTO ObtenerPanelDelDia()
    {
        _sesion.ExigirAdministrador();
        return _reporteDAO.ObtenerPanel(DateOnly.FromDateTime(DateTime.Today));
    }

    /// <summary>Ventas y ganancia de cada día del período (RF-25).</summary>
    public List<VentasDelDiaDTO> ObtenerVentas(DateOnly desde, DateOnly hasta)
    {
        _sesion.ExigirAdministrador();
        Validacion.Periodo(desde, hasta);
        return _reporteDAO.ObtenerVentas(desde, hasta);
    }

    /// <summary>Los 10 productos con más unidades vendidas en el período (RF-26).</summary>
    public List<ProductoVendidoDTO> ObtenerMasVendidos(DateOnly desde, DateOnly hasta)
    {
        _sesion.ExigirAdministrador();
        Validacion.Periodo(desde, hasta);
        return _reporteDAO.ObtenerMasVendidos(desde, hasta, LimiteMasVendidos);
    }

    /// <summary>Inventario valorizado y bajas del mes (RF-27, RF-12).</summary>
    public ReporteInventarioDTO ObtenerInventario()
    {
        _sesion.ExigirAdministrador();
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        List<LineaInventarioDTO> lineas = _reporteDAO.ObtenerInventario();
        return new ReporteInventarioDTO
        {
            Lineas = lineas,
            ValorTotal = lineas.Sum(l => l.ValorInventario),
            Bajas = _reporteDAO.ObtenerBajas(new DateOnly(hoy.Year, hoy.Month, 1), hoy)
        };
    }

    /// <summary>Reporte de ventas en PDF, con los datos de la pantalla y una fila de totales (RF-25).</summary>
    public byte[] GenerarPdfVentas(DateOnly desde, DateOnly hasta)
    {
        List<VentasDelDiaDTO> ventas = ObtenerVentas(desde, hasta);
        List<string[]> filas = [.. ventas.Select(v => FilaDeVentas($"{v.Fecha:dd/MM/yyyy}", [v]))];
        filas.Add(FilaDeVentas("TOTAL", ventas));
        return _pdfService.GenerarReporte($"Ventas del {desde:dd/MM/yyyy} al {hasta:dd/MM/yyyy}",
            ["Fecha", "Ventas", "Efectivo", "Transferencia", "Total", "Ganancia"], filas);
    }

    /// <summary>Productos más vendidos en PDF (RF-26).</summary>
    public byte[] GenerarPdfMasVendidos(DateOnly desde, DateOnly hasta)
    {
        List<string[]> filas = [.. ObtenerMasVendidos(desde, hasta).Select(p => new[]
        {
            p.CodigoBarras, p.NombreProducto, $"{p.UnidadesVendidas}", $"{p.TotalVendido:C2}", $"{p.Ganancia:C2}"
        })];
        return _pdfService.GenerarReporte($"Más vendidos del {desde:dd/MM/yyyy} al {hasta:dd/MM/yyyy}",
            ["Código", "Producto", "Unidades", "Total", "Ganancia"], filas);
    }

    /// <summary>Inventario valorizado y bajas del mes en PDF (RF-27).</summary>
    public byte[] GenerarPdfInventario() => _pdfService.GenerarInventario(ObtenerInventario());

    private static string[] FilaDeVentas(string titulo, List<VentasDelDiaDTO> ventas) =>
    [
        titulo, $"{ventas.Sum(v => v.NumeroVentas)}", $"{ventas.Sum(v => v.TotalEfectivo):C2}",
        $"{ventas.Sum(v => v.TotalTransferencia):C2}", $"{ventas.Sum(v => v.TotalVendido):C2}",
        $"{ventas.Sum(v => v.Ganancia):C2}"
    ];
}
