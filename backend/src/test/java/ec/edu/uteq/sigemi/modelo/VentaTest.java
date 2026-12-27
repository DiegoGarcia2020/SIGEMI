package ec.edu.uteq.sigemi.modelo;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNotNull;
import static org.junit.jupiter.api.Assertions.assertSame;
import static org.junit.jupiter.api.Assertions.assertThrows;

import java.math.BigDecimal;
import org.junit.jupiter.api.Test;

class VentaTest {

    @Test
    void calcularTotal_variasLineas_sumaLosSubtotales() {
        Venta venta = new Venta();
        venta.agregarDetalle(linea(3, "0.50", "0.30"));
        venta.agregarDetalle(linea(1, "2.25", "1.80"));

        assertEquals(new BigDecimal("3.75"), venta.calcularTotal());
    }

    @Test
    void agregarDetalle_lineaNueva_quedaUnidaALaVenta() {
        Venta venta = new Venta();
        DetalleVenta detalle = linea(1, "1.00", "0.80");

        venta.agregarDetalle(detalle);

        assertSame(venta, detalle.getVenta());
    }

    @Test
    void getGanancia_variasUnidades_usaElCostoDeLaLinea() {
        assertEquals(new BigDecimal("0.60"), linea(3, "0.50", "0.30").getGanancia());
    }

    @Test
    void getCambio_pagoEnEfectivo_restaElTotal() {
        Venta venta = new Venta();
        venta.setFormaPago(FormaPago.EFECTIVO);
        venta.setTotalVenta(new BigDecimal("3.75"));
        venta.setMontoRecibido(new BigDecimal("5.00"));

        assertEquals(new BigDecimal("1.25"), venta.getCambio());
    }

    @Test
    void getCambio_transferencia_esCero() {
        Venta venta = new Venta();
        venta.setFormaPago(FormaPago.TRANSFERENCIA);
        venta.setTotalVenta(new BigDecimal("3.75"));

        assertEquals(BigDecimal.ZERO, venta.getCambio());
    }

    @Test
    void anular_ventaConfirmada_guardaQuienCuandoYPorQue() {
        Venta venta = new Venta();
        Usuario administrador = new Usuario();

        venta.anular(administrador, "Error de cobro");

        assertEquals(EstadoVenta.ANULADA, venta.getEstadoVenta());
        assertSame(administrador, venta.getUsuarioAnulacion());
        assertEquals("Error de cobro", venta.getMotivoAnulacion());
        assertNotNull(venta.getFechaAnulacion());
    }

    @Test
    void anular_ventaYaAnulada_lanzaErrorYConservaElMotivo() {
        Venta venta = new Venta();
        venta.anular(new Usuario(), "Error de cobro");

        assertThrows(IllegalStateException.class, () -> venta.anular(new Usuario(), "Otro motivo"));
        assertEquals("Error de cobro", venta.getMotivoAnulacion());
    }

    private static DetalleVenta linea(int cantidad, String precio, String costo) {
        DetalleVenta detalle = new DetalleVenta();
        detalle.setCantidad(cantidad);
        detalle.setPrecioUnitario(new BigDecimal(precio));
        detalle.setCostoUnitario(new BigDecimal(costo));
        return detalle;
    }
}
