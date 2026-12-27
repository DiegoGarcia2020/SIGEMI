package ec.edu.uteq.sigemi.dto;

import ec.edu.uteq.sigemi.modelo.NombreRol;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Size;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Datos para editar un usuario. No tiene contraseña: se cambia aparte (RTF-10, H03). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ActualizacionUsuarioRequest {

    @NotBlank(message = "Escriba el nombre de usuario")
    @Size(max = 30, message = "El nombre de usuario tiene hasta 30 caracteres")
    private String nombreUsuario;

    @NotBlank(message = "Escriba el nombre completo")
    @Size(max = 100, message = "El nombre completo tiene hasta 100 caracteres")
    private String nombreCompleto;

    @NotNull(message = "Elija el rol")
    private NombreRol rol;
}
