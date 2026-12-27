package ec.edu.uteq.sigemi.servicio;

import java.time.Duration;
import org.springframework.stereotype.Component;

/**
 * Deja una sola petición trabajando mientras se restaura un respaldo (A5, E-5).
 *
 * <p>Cuenta las peticiones en curso para que ninguna guarde datos después de la copia del estado actual.
 */
@Component
public class ModoMantenimiento {

    private static final Duration ESPERA_MAXIMA = Duration.ofSeconds(15);

    private int peticionesEnCurso;
    private boolean activo;

    /** Registra una petición; se rechaza si hay mantenimiento. */
    public synchronized void entrar() {
        if (activo) {
            throw new MantenimientoException();
        }
        peticionesEnCurso++;
    }

    public synchronized void salir() {
        peticionesEnCurso--;
        notifyAll();
    }

    /** Rechaza las peticiones nuevas y espera a que terminen las demás. Lo llama la que va a restaurar. */
    public synchronized void iniciar() {
        if (activo) {
            throw new MantenimientoException();
        }
        activo = true;
        long limite = System.nanoTime() + ESPERA_MAXIMA.toNanos();
        try {
            while (peticionesEnCurso > 1) {
                long restante = Duration.ofNanos(limite - System.nanoTime()).toMillis();
                if (restante <= 0) {
                    activo = false;
                    throw new ReglaNegocioException("Hay operaciones en curso; inténtelo de nuevo en un momento");
                }
                wait(restante);
            }
        } catch (InterruptedException interrupcion) {
            activo = false;
            Thread.currentThread().interrupt();
            throw new OperacionFallidaException("Se interrumpió la restauración", interrupcion);
        }
    }

    public synchronized void terminar() {
        activo = false;
    }
}
