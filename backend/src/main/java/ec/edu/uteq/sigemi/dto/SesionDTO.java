package ec.edu.uteq.sigemi.dto;

import ec.edu.uteq.sigemi.modelo.NombreRol;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Usuario con la sesión abierta; la interfaz elige el menú según su rol. */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class SesionDTO {

    private Integer idUsuario;
    private String nombreCompleto;
    private NombreRol rol;
}
