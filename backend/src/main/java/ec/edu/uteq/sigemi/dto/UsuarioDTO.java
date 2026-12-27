package ec.edu.uteq.sigemi.dto;

import ec.edu.uteq.sigemi.modelo.NombreRol;
import java.time.LocalDateTime;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Usuario en la lista del administrador. Nunca lleva la contraseña ni su hash (RNF-09). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class UsuarioDTO {

    private Integer idUsuario;
    private String nombreUsuario;
    private String nombreCompleto;
    private NombreRol rol;
    private Boolean activo;
    private LocalDateTime ultimoAcceso;
}
