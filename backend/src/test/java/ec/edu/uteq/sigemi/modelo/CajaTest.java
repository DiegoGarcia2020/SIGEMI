package ec.edu.uteq.sigemi.modelo;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertNull;
import static org.junit.jupiter.api.Assertions.assertTrue;

import java.math.BigDecimal;
import org.junit.jupiter.api.Test;
import org.springframework.test.util.ReflectionTestUtils;

class CajaTest {

    @Test
    void estaAbierta_cajaNueva_devuelveVerdadero() {
        Caja caja = new Caja();
        assertTrue(caja.estaAbierta());

        caja.setEstadoCaja(EstadoCaja.CERRADA);

        assertFalse(caja.estaAbierta());
    }

    @Test
    void getDiferencia_cajaAbierta_esNula() {
        assertNull(new Caja().getDiferencia());
    }

    @Test
    void getDiferencia_faltaDinero_esNegativa() {
        Caja caja = new Caja();
        caja.setEfectivoContado(new BigDecimal("23.50"));
        // El efectivo esperado lo escribe la base (A9, F07); aquí se simula.
        ReflectionTestUtils.setField(caja, "efectivoEsperado", new BigDecimal("24.00"));

        assertEquals(new BigDecimal("-0.50"), caja.getDiferencia());
    }
}
