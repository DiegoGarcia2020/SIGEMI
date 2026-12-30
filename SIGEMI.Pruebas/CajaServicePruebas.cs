using System.Text;
using SIGEMI.Entidades.DTO;
using SIGEMI.Negocio;

namespace SIGEMI.Pruebas;

[TestClass]
public class CajaServicePruebas : PruebaConBase
{
    [TestMethod]
    public void AbrirCaja_ConOtraAbierta_LanzaReglaNegocio()
    {
        Assert.IsNull(Cajas.ConsultarCajaAbierta());
        Sesion.Iniciar(Cajero);
        Cajas.AbrirCaja(20m);

        Assert.AreEqual("Ya hay una caja abierta.", Rechaza(() => Cajas.AbrirCaja(5m)).Message);
        Rechaza(() => Cajas.AbrirCaja(-1m));
        Assert.IsFalse(Cajas.ConsultarCajaAbierta()!.DeUnDiaAnterior);
    }

    [TestMethod]
    public void CerrarCaja_FaltaUnDolar_LoMuestraEnLaDiferencia()
    {
        int id = CrearProducto("Canasta", 100m, 135.50m, 5);
        Cajas.AbrirCaja(20m);
        Vender(id, 1, 140m);
        Ventas.ConfirmarVenta(new DatosVentaDTO
        {
            FormaPago = Entidades.FormaPago.TRANSFERENCIA,
            TransferenciaConfirmada = true,
            Lineas = [new LineaVentaDTO { IdProducto = id, Cantidad = 1 }]
        });

        CierreCajaDTO cierre = Cajas.CerrarCaja(154.50m);

        Assert.AreEqual(155.50m, cierre.EfectivoEsperado);
        Assert.AreEqual(-1m, cierre.Diferencia);
        Assert.AreEqual(135.50m, cierre.VentasTransferencia);
        Assert.IsNull(cierre.AvisoRespaldo);
        Assert.IsNull(Cajas.ConsultarCajaAbierta());
        Assert.AreEqual("%PDF", Encoding.ASCII.GetString(Cajas.GenerarComprobante(cierre), 0, 4));
        Assert.AreEqual("No hay una caja abierta.", Rechaza(() => Cajas.CerrarCaja(0m)).Message);
    }

    [TestMethod]
    public void CerrarCaja_FallaElRespaldo_LaCajaQuedaCerradaYAvisa()
    {
        Datos.ConexionBD conexion = BaseDePruebas.CrearConexion(BaseDePruebas.Base);
        conexion.Configuracion.CarpetaRespaldos = @"Z:\carpeta\que\no\existe";
        var cajas = new CajaService(Sesion, conexion);
        cajas.AbrirCaja(20m);

        CierreCajaDTO cierre = cajas.CerrarCaja(20m);

        Assert.StartsWith("La caja se cerró, pero falló el respaldo.", cierre.AvisoRespaldo!);
        Assert.IsNull(cajas.ConsultarCajaAbierta());
    }

    [TestMethod]
    public void CerrarCaja_Cajero_LanzaReglaNegocio()
    {
        Sesion.Iniciar(Cajero);
        Cajas.AbrirCaja(20m);

        Rechaza(() => Cajas.CerrarCaja(20m));
        Rechaza(() => Cajas.GenerarComprobante(new CierreCajaDTO()));
        Assert.IsNotNull(Cajas.ConsultarCajaAbierta());
    }

    [TestMethod]
    public void CerrarCaja_FallaAlLeerElResumen_LaCajaSigueAbierta()
    {
        Cajas.AbrirCaja(20m);
        // Sin permiso para leer la forma de pago no se puede armar el resumen del cierre
        BaseDePruebas.Ejecutar("DENY SELECT ON dbo.venta(forma_pago) TO sigemi_app;");

        Assert.Contains("No se guardó ningún cambio", Rechaza(() => Cajas.CerrarCaja(20m)).Message);

        Assert.AreEqual("ABIERTA", BaseDePruebas.Consultar<string>("SELECT estado_caja FROM dbo.caja;"));
    }
}
