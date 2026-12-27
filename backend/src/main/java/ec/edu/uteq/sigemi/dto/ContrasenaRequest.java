package ec.edu.uteq.sigemi.dto;

import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.Size;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Contraseña nueva de un usuario (RF-04). BCrypt admite 72 bytes como máximo. */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ContrasenaRequest {

    static final String MENSAJE = "La contraseña debe tener entre 8 y 72 caracteres";

    @NotBlank(message = MENSAJE)
    @Size(min = 8, max = 72, message = MENSAJE)
    private String contrasenaNueva;

    /** Sin la contraseña, para que no llegue a los registros (RNF-09). */
    @Override
    public String toString() {
        return "ContrasenaRequest[]";
    }
}
