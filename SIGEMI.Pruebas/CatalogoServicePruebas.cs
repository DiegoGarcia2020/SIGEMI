using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;

namespace SIGEMI.Pruebas;

[TestClass]
public class CatalogoServicePruebas : PruebaConBase
{
    [TestMethod]
    public void GuardarCategoria_CrearDesactivarYReactivar_ConservaElRegistro()
    {
        Assert.HasCount(6, Catalogo.ListarCategorias(false));
        Catalogo.GuardarCategoria(new Categoria { NombreCategoria = "Lácteos" });
        Categoria categoria = Catalogo.ListarCategorias(false).Single(c => c.NombreCategoria == "Lácteos");

        Catalogo.DesactivarCategoria(categoria);
        Assert.HasCount(6, Catalogo.ListarCategorias(false));
        Assert.HasCount(7, Catalogo.ListarCategorias(true));

        categoria.Activo = true;
        Catalogo.GuardarCategoria(categoria);
        Assert.HasCount(7, Catalogo.ListarCategorias(false));
        Rechaza(() => Catalogo.GuardarCategoria(new Categoria { NombreCategoria = "lacteos" }));
    }

    [TestMethod]
    public void GuardarProducto_CodigoRepetido_DiceQueYaExiste()
    {
        CrearProductoSinStock("Cola", 0.40m, 0.60m);

        Assert.AreEqual("Ya existe un producto con ese código.",
            Rechaza(() => CrearProductoSinStock("Cola", 0.40m, 0.60m)).Message);
    }

    [TestMethod]
    public void GuardarProducto_DatosNoValidos_LanzaReglaNegocio()
    {
        int paquete = CrearProductoSinStock("Funda", 1m, 2m);
        int suelto = CrearProductoSinStock("Caramelo", 0.02m, 0.05m, paquete, 50);

        Rechaza(() => CrearProductoSinStock("PrecioCero", 0m, 0m));
        Rechaza(() => CrearProductoSinStock("CostoNegativo", -1m, 1m));
        Rechaza(() => CrearProductoSinStock("UnaUnidad", 1m, 2m, paquete, 1));
        Rechaza(() => CrearProductoSinStock("SinPaquete", 1m, 2m, null, 5));
        Assert.StartsWith("El paquete elegido no es válido",
            Rechaza(() => CrearProductoSinStock("SueltoDeSuelto", 1m, 2m, suelto, 5)).Message);
    }

    [TestMethod]
    public void Buscar_CodigoOParteDelNombre_DevuelveElProducto()
    {
        int paquete = CrearProductoSinStock("Funda 100%", 1m, 2m);
        CrearProductoSinStock("Caramelo", 0.02m, 0.05m, paquete, 50);

        ProductoCajaDTO suelto = Catalogo.BuscarPorNombre("ARAME").Single();
        Assert.AreEqual(50, suelto.UnidadesPorPaquete);
        Assert.AreEqual(0, suelto.StockPaquete);
        Assert.IsTrue(suelto.StockBajo);
        Assert.AreEqual("Funda 100%", Catalogo.BuscarPorNombre("0%").Single().NombreProducto);
        Assert.IsEmpty(Catalogo.BuscarPorNombre("_"));
        Assert.HasCount(1, Catalogo.BuscarPorNombre("C-Caramelo"));
        Assert.IsNull(Catalogo.BuscarPorCodigo("no existe"));
    }

    [TestMethod]
    public void CambiarPrecio_ConVentasAnteriores_NoCambiaEsasVentasNiElStock()
    {
        int id = CrearProducto("Cola", 0.40m, 0.60m, 10);
        Cajas.AbrirCaja(0m);
        TicketDTO ticket = Vender(id, 1, 1m);

        Catalogo.CambiarPrecio(id, 0.75m);

        Assert.AreEqual(0.75m, Catalogo.BuscarPorCodigo("C-Cola")!.PrecioVenta);
        Assert.AreEqual(0.60m, Ventas.ObtenerTicket(ticket.IdVenta).TotalVenta);
        Assert.AreEqual(9, Stock(id));
        Rechaza(() => Catalogo.CambiarPrecio(id, 0m));
    }

    [TestMethod]
    public void DesactivarProducto_ProductoActivo_NoApareceEnLaBusqueda()
    {
        int id = CrearProductoSinStock("Cola", 0.40m, 0.60m);

        Catalogo.DesactivarProducto(id);

        Assert.IsNull(Catalogo.BuscarPorCodigo("C-Cola"));
        Assert.IsFalse(Catalogo.ListarProductos().Single().Activo);
    }

    [TestMethod]
    public void Operaciones_Cajero_SoloPuedeBuscar()
    {
        int id = CrearProductoSinStock("Cola", 0.40m, 0.60m);
        Sesion.Iniciar(Cajero);

        Assert.HasCount(1, Catalogo.BuscarPorNombre("cola"));
        Rechaza(() => Catalogo.CambiarPrecio(id, 0.10m));
        Rechaza(() => Catalogo.ListarProductos());
        Rechaza(() => Catalogo.DesactivarProducto(id));
        Rechaza(() => Catalogo.ListarCategorias(false));
    }

    [TestMethod]
    public void BuscarPorNombre_SoloSueltosConMasDeVeinteCoincidencias_EncuentraElSuelto()
    {
        int paquete = CrearProductoSinStock("Dulce 00", 1m, 2m);
        for (int i = 1; i <= 21; i++)
        {
            CrearProductoSinStock($"Dulce {i:00}", 1m, 2m);
        }
        CrearProductoSinStock("Dulce suelto", 0.02m, 0.05m, paquete, 50);

        Assert.HasCount(20, Catalogo.BuscarPorNombre("Dulce"));
        Assert.AreEqual("Dulce suelto", Catalogo.BuscarPorNombre("Dulce", true).Single().NombreProducto);
    }
}
