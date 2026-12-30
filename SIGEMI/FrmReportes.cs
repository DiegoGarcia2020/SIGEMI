using SIGEMI.Entidades.DTO;
using SIGEMI.Negocio;

namespace SIGEMI;

/// <summary>Reportes en pantalla y en PDF (módulo 14.8, RF-25 a RF-27).</summary>
public partial class FrmReportes : Form
{
    private const int Ventas = 0;
    private const int MasVendidos = 1;

    private readonly ReporteService _reporteService;

    public FrmReportes(SesionActual sesion)
    {
        InitializeComponent();
        Estilo.Aplicar(this, btnVer);
        Estilo.Etiqueta(lblTotal, 18F);
        cboTipo.Items.AddRange(["Ventas y ganancia", "Productos más vendidos", "Inventario"]);
        _reporteService = new ReporteService(sesion);
    }

    private DateOnly Desde => DateOnly.FromDateTime(dtpDesde.Value);

    private DateOnly Hasta => DateOnly.FromDateTime(dtpHasta.Value);

    private void FrmReportes_Load(object? sender, EventArgs e)
    {
        dtpDesde.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        cboTipo.SelectedIndex = Ventas;
    }

    private void cboTipo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        bool inventario = cboTipo.SelectedIndex is not (Ventas or MasVendidos);
        dtpDesde.Enabled = !inventario;
        dtpHasta.Enabled = !inventario;
        lblBajas.Visible = inventario;
        dgvBajas.Visible = inventario;
        dgvDatos.Height = (inventario ? lblBajas.Top - 10 : dgvBajas.Bottom) - dgvDatos.Top;
        VerReporte();
    }

    private void btnVer_Click(object? sender, EventArgs e) => VerReporte();

    private void btnPdf_Click(object? sender, EventArgs e) => GuardarPdf();

    private void VerReporte() => Dialogos.Intentar(() =>
    {
        switch (cboTipo.SelectedIndex)
        {
            case Ventas:
                MostrarVentas(_reporteService.ObtenerVentas(Desde, Hasta));
                break;
            case MasVendidos:
                MostrarMasVendidos(_reporteService.ObtenerMasVendidos(Desde, Hasta));
                break;
            default:
                MostrarInventario(_reporteService.ObtenerInventario());
                break;
        }
    });

    private void MostrarVentas(List<VentasDelDiaDTO> ventas)
    {
        lblTotal.Text = $"Vendido {ventas.Sum(v => v.TotalVendido):C2} · Ganancia {ventas.Sum(v => v.Ganancia):C2}";
        Tablas.Mostrar(dgvDatos, ventas,
            new("Fecha", 20, v => v.Fecha),
            new("Ventas", 14, v => v.NumeroVentas),
            new("Efectivo", 18, v => v.TotalEfectivo),
            new("Transferencia", 18, v => v.TotalTransferencia),
            new("Total", 18, v => v.TotalVendido),
            new("Ganancia", 18, v => v.Ganancia));
    }

    private void MostrarMasVendidos(List<ProductoVendidoDTO> productos)
    {
        lblTotal.Text = $"{productos.Sum(p => p.UnidadesVendidas)} unidades en {productos.Count} productos";
        Tablas.Mostrar(dgvDatos, productos,
            new("Código", 30, p => p.CodigoBarras),
            new("Producto", 44, p => p.NombreProducto),
            new("Unidades", 14, p => p.UnidadesVendidas),
            new("Total", 18, p => p.TotalVendido),
            new("Ganancia", 18, p => p.Ganancia));
    }

    private void MostrarInventario(ReporteInventarioDTO inventario)
    {
        lblTotal.Text = $"Valor del inventario {inventario.ValorTotal:C2}";
        Tablas.Mostrar(dgvDatos, inventario.Lineas,
            new("Producto", 44, l => l.NombreProducto),
            new("Categoría", 30, l => l.NombreCategoria),
            new("Stock", 12, l => l.Stock),
            new("Costo", 16, l => l.Costo),
            new("Valor", 18, l => l.ValorInventario),
            new("Estado", 18, l => !l.Activo ? "Desactivado" : l.StockBajo ? "Stock bajo" : ""));
        Tablas.Mostrar(dgvBajas, inventario.Bajas,
            new("Fecha", 22, b => b.FechaMovimiento),
            new("Producto", 40, b => b.NombreProducto),
            new("Cantidad", 14, b => b.Cantidad),
            new("Motivo", 40, b => b.Motivo),
            new("Usuario", 18, b => b.Usuario));
    }

    private void GuardarPdf()
    {
        byte[] pdf = [];
        string nombre = "";
        bool generado = Dialogos.Intentar(() => (pdf, nombre) = cboTipo.SelectedIndex switch
        {
            Ventas => (_reporteService.GenerarPdfVentas(Desde, Hasta), $"Ventas_{Desde:yyyyMMdd}_{Hasta:yyyyMMdd}.pdf"),
            MasVendidos => (_reporteService.GenerarPdfMasVendidos(Desde, Hasta),
                $"Mas_vendidos_{Desde:yyyyMMdd}_{Hasta:yyyyMMdd}.pdf"),
            _ => (_reporteService.GenerarPdfInventario(), $"Inventario_{DateTime.Today:yyyyMMdd}.pdf")
        });
        if (generado)
        {
            Dialogos.GuardarPdf(pdf, nombre);
        }
    }
}
