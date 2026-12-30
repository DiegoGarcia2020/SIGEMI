using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;

namespace SIGEMI.Pruebas;

[TestClass]
public class VentaServicePruebas : PruebaConBase
{
    [TestMethod]
    public void ConfirmarVenta_EnEfectivo_DescuentaStockYCalculaElCambio()
    {
        int id = CrearProducto("Cola", 0.40m, 1.25m, 10);
        Sesion.Iniciar(Cajero);
        Cajas.AbrirCaja(20m);

        TicketDTO ticket = Vender(id, 3, 5m);

        Assert.AreEqual(3.75m, ticket.TotalVenta);
        Assert.AreEqual(1.25m, ticket.Cambio);
        Assert.AreEqual("Persona cajero", ticket.Cajero);
        Assert.AreEqual(7, Stock(id));
        Assert.AreEqual(0.40m, BaseDePruebas.Consultar<decimal>("SELECT costo_unitario FROM dbo.detalle_venta;"));
        TicketDTO guardado = Ventas.ObtenerTicket(ticket.IdVenta);
        Assert.AreEqual(ticket.Cambio, guardado.Cambio);
        Assert.AreEqual("Cola", guardado.Lineas.Single().NombreProducto);
    }

    [TestMethod]
    public void ConfirmarVenta_Transferencia_ExigeConfirmarElAviso()
    {
        int id = CrearProducto("Cola", 0.40m, 1.25m, 10);
        Cajas.AbrirCaja(20m);
        var datos = new DatosVentaDTO
        {
            FormaPago = FormaPago.TRANSFERENCIA,
            Lineas = [new LineaVentaDTO { IdProducto = id, Cantidad = 1 }]
        };
        Rechaza(() => Ventas.ConfirmarVenta(datos));

        datos.TransferenciaConfirmada = true;
        datos.ReferenciaTransferencia = " 12345 ";
        TicketDTO ticket = Ventas.ConfirmarVenta(datos);

        Assert.AreEqual(0m, ticket.Cambio);
        Assert.AreEqual("12345", Ventas.ListarVentasDeCaja().Single().ReferenciaTransferencia);
    }

    [TestMethod]
    public void ConfirmarVenta_SinCaja_DiceQueSeAbra()
    {
        int id = CrearProducto("Cola", 0.40m, 1.25m, 10);

        Assert.AreEqual("Abra la caja para vender", Rechaza(() => Vender(id, 1, 5m)).Message);
        Assert.IsEmpty(Ventas.ListarVentasDeCaja());
    }

    [TestMethod]
    public void ConfirmarVenta_CajaDeUnDiaAnterior_PideCerrarla()
    {
        int id = CrearProducto("Cola", 0.40m, 1.25m, 10);
        // sigemi_app no elige la fecha de apertura, y T14 no deja cambiarla: la caja se crea ya con la de ayer
        BaseDePruebas.Ejecutar($"""
            INSERT INTO dbo.caja (id_usuario_apertura, fecha_apertura, monto_inicial)
            VALUES ({Cajero.IdUsuario}, DATEADD(DAY, -1, SYSDATETIME()), 20);
            """);
        Sesion.Iniciar(Cajero);

        Assert.AreEqual($"Falta cerrar la caja del {DateTime.Today.AddDays(-1):dd/MM/yyyy}; avise al Administrador.",
            Rechaza(() => Vender(id, 1, 5m)).Message);

        Assert.AreEqual(0, Contar("venta"));
        Assert.AreEqual(10, Stock(id));
    }

    [TestMethod]
    public void ConfirmarVenta_AlgoNoEsValido_NoGuardaNada()
    {
        int id = CrearProducto("Cola", 0.40m, 1.25m, 3);
        Cajas.AbrirCaja(20m);

        Assert.StartsWith("Solo hay 3 unidades", Rechaza(() => Vender(id, 4, 50m)).Message);
        Assert.StartsWith("Falta $0,25", Rechaza(() => Vender(id, 1, 1m)).Message);
        Rechaza(() => Vender(id, 0, 1m));
        Rechaza(() => Ventas.ConfirmarVenta(new DatosVentaDTO()));
        var linea = new LineaVentaDTO { IdProducto = id, Cantidad = 1 };
        Rechaza(() => Ventas.ConfirmarVenta(new DatosVentaDTO { MontoRecibido = 9m, Lineas = [linea, linea] }));

        Assert.AreEqual(0, Contar("venta"));
        Assert.AreEqual(3, Stock(id));
    }

    [TestMethod]
    public void AnularVenta_DeLaCajaAbierta_ReponeElStock()
    {
        int id = CrearProducto("Cola", 0.40m, 1.25m, 10);
        Cajas.AbrirCaja(20m);
        int venta = Vender(id, 2, 5m).IdVenta;

        Rechaza(() => Ventas.AnularVenta(venta, " "));
        Ventas.AnularVenta(venta, "Cobro equivocado");

        Assert.AreEqual(10, Stock(id));
        Assert.AreEqual(20m, Cajas.ConsultarCajaAbierta()!.EfectivoAcumulado);
        Assert.AreEqual("La venta ya está anulada.", Rechaza(() => Ventas.AnularVenta(venta, "Otra vez")).Message);
        Assert.AreEqual(10, Stock(id));
    }

    [TestMethod]
    public void AnularVenta_VentaDeOtraCaja_LanzaReglaNegocio()
    {
        int id = CrearProducto("Cola", 0.40m, 1.25m, 10);
        Cajas.AbrirCaja(20m);
        int venta = Vender(id, 2, 5m).IdVenta;
        Cajas.CerrarCaja(22.50m);
        Cajas.AbrirCaja(20m);

        Assert.AreEqual("Solo se anulan ventas de la caja abierta.",
            Rechaza(() => Ventas.AnularVenta(venta, "Tarde")).Message);
        Sesion.Iniciar(Cajero);
        Rechaza(() => Ventas.AnularVenta(venta, "Sin permiso"));
        Rechaza(() => Ventas.ListarVentasDeCaja());
    }

    [TestMethod]
    public void AnularVenta_FallaAlReponerElStock_NoCambiaNada()
    {
        int primero = CrearProducto("Uno", 1m, 2m, 10);
        int segundo = CrearProducto("Dos", 1m, 2m, 10);
        Cajas.AbrirCaja(20m);
        int venta = Ventas.ConfirmarVenta(new DatosVentaDTO
        {
            MontoRecibido = 10m,
            Lineas = [new() { IdProducto = primero, Cantidad = 1 }, new() { IdProducto = segundo, Cantidad = 1 }]
        }).IdVenta;
        // Con el stock en el máximo de INT, sumar una unidad al segundo producto falla (error 8115)
        BaseDePruebas.Ejecutar($"UPDATE dbo.producto SET stock = 2147483647 WHERE id_producto = {segundo};");

        Rechaza(() => Ventas.AnularVenta(venta, "Error"));

        Assert.AreEqual(9, Stock(primero));
        Assert.AreEqual(EstadoVenta.CONFIRMADA, Ventas.ListarVentasDeCaja().Single().EstadoVenta);
    }

    [TestMethod]
    public void ConfirmarVenta_FallaAlDescontarElStock_NoGuardaNada()
    {
        int primero = CrearProducto("Uno", 1m, 2m, 10);
        int segundo = CrearProducto("Dos", 1m, 2m, 10);
        Cajas.AbrirCaja(20m);
        // El segundo producto falla cuando la venta ya está guardada y el primero ya se descontó
        BaseDePruebas.Ejecutar($"""
            EXEC ('CREATE TRIGGER dbo.trg_falla ON dbo.producto AFTER UPDATE AS
                   IF EXISTS (SELECT 1 FROM inserted WHERE id_producto = {segundo}) THROW 59999, ''falla'', 1;');
            """);

        Rechaza(() => Ventas.ConfirmarVenta(new DatosVentaDTO
        {
            MontoRecibido = 10m,
            Lineas = [new() { IdProducto = primero, Cantidad = 1 }, new() { IdProducto = segundo, Cantidad = 1 }]
        }));

        Assert.AreEqual(0, Contar("venta"));
        Assert.AreEqual(10, Stock(primero));
    }

    [TestMethod]
    public void ConfirmarVenta_ProductoLlegaAlMinimo_AvisaStockBajo()
    {
        int id = CrearProducto("Cola", 0.40m, 1.25m, 7);
        Cajas.AbrirCaja(20m);

        Assert.IsEmpty(Vender(id, 1, 5m).StockBajo);
        TicketDTO ticket = Vender(id, 1, 5m);

        Assert.AreEqual("Stock bajo: Cola (5).", StockBajoDTO.Describir(ticket.StockBajo));
    }
}
