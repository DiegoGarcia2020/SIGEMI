package ec.edu.uteq.sigemi.dto;

import java.time.LocalDateTime;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Respaldo disponible para restaurar (RF-28). Avisa si falta la copia en la memoria USB (A5, DA-05). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class RespaldoDTO {

    private String nombreArchivo;
    private LocalDateTime fecha;
    private Long tamanoBytes;
    private boolean copiaEnUsb;
}
