using System.Text;
using SIGEMI.Entidades.DTO;
using SIGEMI.Negocio;

namespace SIGEMI.Pruebas;

[TestClass]
public class ReporteServicePruebas : PruebaConBase
{
    private static DateOnly Hoy => DateOnly.FromDateTime(DateTime.Today);

    private ReporteService Reportes => new(Sesion, Conexion);

    [TestMethod]
    public void Reportes_VentaDeUnDolarConCostoSetenta_GananTreintaCentavos()
    {
        int id = CrearProducto("Cola", 0.70m, 1m, 10);
        Cajas.AbrirCaja(0m);
        Vender(id, 1, 1m);
        Ventas.AnularVenta(Vender(id, 2, 2m).IdVenta, "Error");
        Inventario.RegistrarBaja(id, 1, "Rota");

        PanelDTO panel = Reportes.ObtenerPanelDelDia();
        Assert.AreEqual(1, panel.NumeroVentas);
        Assert.AreEqual(1m, panel.TotalVendido);
        Assert.AreEqual(1, panel.ProductosVendidos);
        Assert.AreEqual(0.30m, Reportes.ObtenerVentas(Hoy, Hoy).Single().Ganancia);
        Assert.AreEqual(1, Reportes.ObtenerMasVendidos(Hoy, Hoy).Single().UnidadesVendidas);
        ReporteInventarioDTO inventario = Reportes.ObtenerInventario();
        Assert.AreEqual(8 * 0.70m, inventario.ValorTotal);
        Assert.AreEqual("Rota", inventario.Bajas.Single().Motivo);
    }

    [TestMethod]
    public void GenerarPdf_LosTresReportes_DevuelvenUnPdf()
    {
        CrearProducto("Cola", 0.70m, 1m, 10);

        foreach (byte[] pdf in new[]
        {
            Reportes.GenerarPdfVentas(Hoy, Hoy), Reportes.GenerarPdfMasVendidos(Hoy, Hoy),
            Reportes.GenerarPdfInventario()
        })
        {
            Assert.AreEqual("%PDF", Encoding.ASCII.GetString(pdf, 0, 4));
        }
    }

    [TestMethod]
    public void Reportes_PeriodoAlRevesOCajero_LanzanReglaNegocio()
    {
        Assert.StartsWith("Período no válido", Rechaza(() => Reportes.ObtenerVentas(Hoy, Hoy.AddDays(-1))).Message);
        Rechaza(() => Reportes.ObtenerMasVendidos(Hoy, Hoy.AddDays(-1)));

        Sesion.Iniciar(Cajero);
        Rechaza(() => Reportes.ObtenerPanelDelDia());
        Rechaza(() => Reportes.ObtenerInventario());
        Rechaza(() => Reportes.GenerarPdfVentas(Hoy, Hoy));
    }

    [TestMethod]
    public void ObtenerInventario_ProductoDesactivadoConStock_LoIncluyeSinAlerta()
    {
        int conStock = CrearProducto("Cola", 0.70m, 1m, 4);
        int sinStock = CrearProductoSinStock("Agua", 0.20m, 0.50m);
        Catalogo.DesactivarProducto(conStock);
        Catalogo.DesactivarProducto(sinStock);

        LineaInventarioDTO linea = Reportes.ObtenerInventario().Lineas.Single();

        Assert.AreEqual(2.80m, Reportes.ObtenerInventario().ValorTotal);
        Assert.IsFalse(linea.Activo);
        Assert.IsFalse(linea.StockBajo);
        Assert.IsEmpty(Inventario.ListarStockBajo());
    }

    [TestMethod]
    public void ObtenerMasVendidos_OnceProductos_DevuelveLosDiezPrimerosEnOrden()
    {
        Cajas.AbrirCaja(0m);
        for (int i = 1; i <= 11; i++)
        {
            Vender(CrearProducto($"Producto {i:00}", 1m, 2m, 20), i, 50m);
        }

        List<ProductoVendidoDTO> productos = Reportes.ObtenerMasVendidos(Hoy, Hoy);

        CollectionAssert.AreEqual(Enumerable.Range(2, 10).Reverse().ToList(),
            productos.Select(p => p.UnidadesVendidas).ToList());
    }
}
