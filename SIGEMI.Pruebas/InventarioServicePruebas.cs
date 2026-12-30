using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;

namespace SIGEMI.Pruebas;

[TestClass]
public class InventarioServicePruebas : PruebaConBase
{
    private static DateOnly Hoy => DateOnly.FromDateTime(DateTime.Today);

    [TestMethod]
    public void GuardarProveedor_SoloConNombre_SeRegistraYSeDesactiva()
    {
        Inventario.GuardarProveedor(new Proveedor { NombreProveedor = "Distribuidora", Telefono = " " });
        Proveedor proveedor = Inventario.ListarProveedores().Single();
        Assert.IsNull(proveedor.Telefono);

        proveedor.Ruc = "123";
        Assert.AreEqual("El RUC debe tener 13 números.", Rechaza(() => Inventario.GuardarProveedor(proveedor)).Message);
        proveedor.Ruc = "1200000000001";
        Inventario.DesactivarProveedor(proveedor);
        Assert.IsEmpty(Inventario.ListarProveedores());
    }

    [TestMethod]
    public void RegistrarIngreso_DiezUnidades_SumaStockYReemplazaElCosto()
    {
        int id = CrearProducto("Cola", 0.40m, 0.60m, 5);

        Ingresar("F-2", id, 10, 0.45m);

        Assert.AreEqual(15, Stock(id));
        Assert.AreEqual(0.45m, Costo(id));
        Assert.HasCount(2, Inventario.ListarIngresos(Hoy, Hoy));
        Assert.AreEqual("Esa factura del proveedor ya está registrada.",
            Rechaza(() => Ingresar("F-2", id, 1, 1m)).Message);
        Assert.AreEqual(15, Stock(id));
    }

    [TestMethod]
    public void RegistrarIngreso_DatosNoValidos_NoGuardaNada()
    {
        int id = CrearProductoSinStock("Cola", 0.40m, 0.60m);

        Rechaza(() => Ingresar("F-1", id, 0, 1m));
        Rechaza(() => Ingresar("F-1", id, 1, -1m));
        Rechaza(() => Ingresar(" ", id, 1, 1m));
        Rechaza(() => Ingresar("F-1", 999, 1, 1m));
        Rechaza(() => Inventario.RegistrarIngreso(new DatosIngresoDTO { IdProveedor = 1, NumeroFactura = "F-1" }));
        Rechaza(() => Inventario.RegistrarIngreso(new DatosIngresoDTO()));
        Assert.AreEqual(0, Contar("ingreso"));
    }

    [TestMethod]
    public void AnularIngreso_ElUltimo_DevuelveStockYCostoAnterior()
    {
        int id = CrearProducto("Cola", 0.40m, 0.60m, 5);
        int ingreso = Ingresar("F-2", id, 10, 0.45m);

        Inventario.AnularIngreso(ingreso, "Factura equivocada");

        Assert.AreEqual(5, Stock(id));
        Assert.AreEqual(0.40m, Costo(id));
        Assert.AreEqual("El ingreso ya está anulado.",
            Rechaza(() => Inventario.AnularIngreso(ingreso, "Otra vez")).Message);
        Rechaza(() => Inventario.AnularIngreso(999, "No existe"));
    }

    [TestMethod]
    public void AnularIngreso_ConOtroPosterior_NoCambiaElCostoVigente()
    {
        int id = CrearProducto("Cola", 0.40m, 0.60m, 5);
        int segundo = Ingresar("F-2", id, 10, 0.45m);
        int tercero = Ingresar("F-3", id, 10, 0.50m);

        Inventario.AnularIngreso(segundo, "Error");
        Assert.AreEqual(0.50m, Costo(id));

        // Al anular también el tercero, el costo no puede volver a 0,45, que era de un ingreso anulado
        Inventario.AnularIngreso(tercero, "Error");
        Assert.AreEqual(0.40m, Costo(id));
        Assert.AreEqual(5, Stock(id));
    }

    [TestMethod]
    public void AnularIngreso_StockInsuficiente_ExplicaPorQueYNoCambiaNada()
    {
        int id = CrearProductoSinStock("Cola", 0.40m, 0.60m);
        int ingreso = Ingresar("F-1", id, 10, 0.45m);
        Inventario.RegistrarBaja(id, 4, "Vencidas");

        Assert.Contains("solo quedan 6", Rechaza(() => Inventario.AnularIngreso(ingreso, "Error")).Message);

        Assert.AreEqual(6, Stock(id));
        Assert.AreEqual(EstadoIngreso.REGISTRADO, Inventario.ListarIngresos(Hoy, Hoy).Single().EstadoIngreso);
    }

    [TestMethod]
    public void RegistrarBaja_MasDeLasQueHay_LanzaReglaNegocio()
    {
        int id = CrearProducto("Cola", 0.40m, 0.60m, 3);

        Rechaza(() => Inventario.RegistrarBaja(id, 4, "Rotas"));
        Rechaza(() => Inventario.RegistrarBaja(id, 1, "  "));
        Inventario.RegistrarBaja(id, 3, "Rotas");

        Assert.AreEqual(0, Stock(id));
        Assert.AreEqual(1, Contar("movimiento_inventario"));
    }

    [TestMethod]
    public void AbrirPaquete_UnoDeCincuenta_RestaUnoYSumaCincuenta()
    {
        int paquete = CrearProducto("Funda", 1m, 2m, 2);
        int suelto = CrearProductoSinStock("Caramelo", 0.02m, 0.05m, paquete, 50);
        Sesion.Iniciar(Cajero);

        Inventario.AbrirPaquete(suelto, 1);

        Assert.AreEqual(1, Stock(paquete));
        Assert.AreEqual(50, Stock(suelto));
        Assert.AreEqual(2, Contar("movimiento_inventario"));
        Assert.StartsWith("Solo hay 1 unidad", Rechaza(() => Inventario.AbrirPaquete(suelto, 2)).Message);
        Rechaza(() => Inventario.AbrirPaquete(paquete, 1));
        Assert.AreEqual(50, Stock(suelto));
    }

    [TestMethod]
    public void AnotarSolicitud_TresVeces_QuedaUnaLineaConTres()
    {
        int id = CrearProductoSinStock("Cola", 0.40m, 0.60m);
        Sesion.Iniciar(Cajero);
        Inventario.AnotarSolicitud(null, "Pilas AA");
        Inventario.AnotarSolicitud(null, " pilas aa ");
        Inventario.AnotarSolicitud(null, "PILAS AA");
        Inventario.AnotarSolicitud(id, "Cola");
        Rechaza(() => Inventario.AtenderSolicitud(1));

        Sesion.Iniciar(Administrador);
        ProductoSolicitado pilas = Inventario.ListarSolicitudesPendientes()[0];
        Assert.AreEqual(3, pilas.NumeroSolicitudes);
        Inventario.AtenderSolicitud(pilas.IdSolicitud);
        Assert.HasCount(1, Inventario.ListarSolicitudesPendientes());
    }

    [TestMethod]
    public void ListarStockBajo_ProductoEnElMinimo_Aparece()
    {
        CrearProducto("Cinco", 1m, 2m, 5);
        CrearProducto("Seis", 1m, 2m, 6);

        Assert.AreEqual("Cinco", Inventario.ListarStockBajo().Single().NombreProducto);
    }

    [TestMethod]
    public void Operaciones_Cajero_LanzanReglaNegocio()
    {
        int id = CrearProducto("Cola", 0.40m, 0.60m, 3);
        Sesion.Iniciar(Cajero);

        Rechaza(() => Inventario.RegistrarBaja(id, 1, "Rota"));
        Rechaza(() => Inventario.AnularIngreso(1, "Error"));
        Rechaza(() => Inventario.RegistrarIngreso(new DatosIngresoDTO()));
        Rechaza(() => Inventario.ListarProveedores());
        Rechaza(() => Inventario.ListarSolicitudesPendientes());
        Rechaza(() => Inventario.ListarStockBajo());
    }

    [TestMethod]
    public void OperacionesQueRestanStock_ProductoLlegaAlMinimo_AvisanStockBajo()
    {
        int cola = CrearProducto("Cola", 0.40m, 0.60m, 6);
        int agua = CrearProductoSinStock("Agua", 0.20m, 0.50m);
        int ingreso = Ingresar("F-9", agua, 10, 0.20m);
        int paquete = CrearProducto("Funda", 1m, 2m, 7);
        int suelto = CrearProductoSinStock("Caramelo", 0.02m, 0.05m, paquete, 50);

        Assert.AreEqual(5, Inventario.RegistrarBaja(cola, 1, "Rota").Single().Stock);
        Assert.AreEqual("Agua", Inventario.AnularIngreso(ingreso, "Error").Single().NombreProducto);
        Assert.IsEmpty(Inventario.AbrirPaquete(suelto, 1));
        Assert.AreEqual("Funda", Inventario.AbrirPaquete(suelto, 1).Single().NombreProducto);
    }
}
