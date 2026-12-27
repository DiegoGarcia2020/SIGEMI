package ec.edu.uteq.sigemi.servicio;

import static org.junit.jupiter.api.Assertions.assertDoesNotThrow;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertThrows;

import java.util.concurrent.CompletableFuture;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.TimeoutException;
import org.junit.jupiter.api.Test;

class ModoMantenimientoTest {

    private final ModoMantenimiento mantenimiento = new ModoMantenimiento();

    @Test
    void entrar_enMantenimiento_seRechazaHastaQueTermina() {
        mantenimiento.entrar();
        mantenimiento.iniciar();
        assertThrows(MantenimientoException.class, mantenimiento::entrar);
        assertThrows(MantenimientoException.class, mantenimiento::iniciar);

        mantenimiento.terminar();

        assertDoesNotThrow(mantenimiento::entrar);
    }

    @Test
    void iniciar_conOtraPeticionEnCurso_esperaAQueTermine() throws Exception {
        mantenimiento.entrar();
        mantenimiento.entrar();
        CompletableFuture<Void> restauracion = CompletableFuture.runAsync(mantenimiento::iniciar);
        assertThrows(TimeoutException.class, () -> restauracion.get(200, TimeUnit.MILLISECONDS));

        mantenimiento.salir();

        restauracion.get(5, TimeUnit.SECONDS);
        assertFalse(restauracion.isCompletedExceptionally());
    }
}
