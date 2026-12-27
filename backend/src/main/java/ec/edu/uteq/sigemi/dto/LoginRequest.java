package ec.edu.uteq.sigemi.dto;

import jakarta.validation.constraints.NotBlank;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Datos para iniciar sesión (RF-01). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class LoginRequest {

    @NotBlank(message = "Escriba su usuario")
    private String nombreUsuario;

    @NotBlank(message = "Escriba su contraseña")
    private String contrasena;

    /** Sin la contraseña, para que no llegue a los registros (RNF-09). */
    @Override
    public String toString() {
        return "LoginRequest[nombreUsuario=" + nombreUsuario + "]";
    }
}
