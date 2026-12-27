package ec.edu.uteq.sigemi.dto;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Respuesta de error de la API: un mensaje que la pantalla puede mostrar. */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ErrorDTO {

    private String mensaje;
}
