package ec.edu.uteq.sigemi.servicio;

import java.time.LocalDateTime;

/** Avisa que se cerró la caja. El respaldo lo atiende después de guardar el cierre (A9, E08). */
public record CajaCerradaEvent(Integer idCaja, LocalDateTime fechaCierre) {
}
