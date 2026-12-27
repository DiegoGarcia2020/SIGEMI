package ec.edu.uteq.sigemi.dto;

import java.time.LocalDateTime;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Producto solicitado pendiente, con cuántas veces lo pidieron (RF-15). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class SolicitudDTO {

    private Integer idSolicitud;
    private String descripcionProducto;
    private Integer numeroSolicitudes;
    private LocalDateTime fechaUltimaSolicitud;
}
