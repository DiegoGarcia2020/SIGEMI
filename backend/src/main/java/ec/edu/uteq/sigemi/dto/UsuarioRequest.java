package ec.edu.uteq.sigemi.dto;

import ec.edu.uteq.sigemi.modelo.NombreRol;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Size;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Datos para crear un usuario (RF-04). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class UsuarioRequest {

    @NotBlank(message = "Escriba el nombre de usuario")
    @Size(max = 30, message = "El nombre de usuario tiene hasta 30 caracteres")
    private String nombreUsuario;

    @NotBlank(message = "Escriba el nombre completo")
    @Size(max = 100, message = "El nombre completo tiene hasta 100 caracteres")
    private String nombreCompleto;

    @NotNull(message = "Elija el rol")
    private NombreRol rol;

    @NotBlank(message = ContrasenaRequest.MENSAJE)
    @Size(min = 8, max = 72, message = ContrasenaRequest.MENSAJE)
    private String contrasena;

    /** Sin la contraseña, para que no llegue a los registros (RNF-09). */
    @Override
    public String toString() {
        return "UsuarioRequest[nombreUsuario=" + nombreUsuario + ", rol=" + rol + "]";
    }
}
