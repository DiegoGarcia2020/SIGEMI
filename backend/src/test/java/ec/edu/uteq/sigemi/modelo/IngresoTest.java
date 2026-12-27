package ec.edu.uteq.sigemi.modelo;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNotNull;
import static org.junit.jupiter.api.Assertions.assertNull;
import static org.junit.jupiter.api.Assertions.assertSame;
import static org.junit.jupiter.api.Assertions.assertThrows;

import org.junit.jupiter.api.Test;

class IngresoTest {

    @Test
    void crear_ingresoNuevo_noTieneHoraHastaQueElServicioLaAsigne() {
        assertNull(new Ingreso().getFechaRegistro());
    }

    @Test
    void agregarDetalle_lineaNueva_quedaUnidaAlIngreso() {
        Ingreso ingreso = new Ingreso();
        DetalleIngreso detalle = new DetalleIngreso();

        ingreso.agregarDetalle(detalle);

        assertSame(ingreso, detalle.getIngreso());
        assertEquals(1, ingreso.getDetalles().size());
    }

    @Test
    void anular_ingresoRegistrado_guardaMotivoYFecha() {
        Ingreso ingreso = new Ingreso();

        ingreso.anular("Factura duplicada");

        assertEquals(EstadoIngreso.ANULADO, ingreso.getEstadoIngreso());
        assertEquals("Factura duplicada", ingreso.getMotivoAnulacion());
        assertNotNull(ingreso.getFechaAnulacion());
    }

    @Test
    void anular_ingresoYaAnulado_lanzaError() {
        Ingreso ingreso = new Ingreso();
        ingreso.anular("Factura duplicada");

        assertThrows(IllegalStateException.class, () -> ingreso.anular("Otro motivo"));
    }
}
