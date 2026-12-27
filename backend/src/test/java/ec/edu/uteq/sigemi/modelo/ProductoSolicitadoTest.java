package ec.edu.uteq.sigemi.modelo;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;

import org.junit.jupiter.api.Test;

class ProductoSolicitadoTest {

    @Test
    void registrarNuevaSolicitud_solicitudPendiente_sumaUnPedidoYActualizaLaFecha() {
        ProductoSolicitado solicitud = new ProductoSolicitado();
        assertEquals(solicitud.getFechaPrimeraSolicitud(), solicitud.getFechaUltimaSolicitud());

        solicitud.registrarNuevaSolicitud();

        assertEquals(2, solicitud.getNumeroSolicitudes());
        assertFalse(solicitud.getFechaUltimaSolicitud().isBefore(solicitud.getFechaPrimeraSolicitud()));
    }

    @Test
    void atender_solicitudPendiente_quedaAtendida() {
        ProductoSolicitado solicitud = new ProductoSolicitado();

        solicitud.atender();

        assertEquals(EstadoSolicitud.ATENDIDA, solicitud.getEstadoSolicitud());
    }
}
