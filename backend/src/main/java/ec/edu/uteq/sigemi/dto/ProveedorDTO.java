package ec.edu.uteq.sigemi.dto;

import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.Pattern;
import jakarta.validation.constraints.Size;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Proveedor (RF-09). Solo el nombre es obligatorio. Al guardar, vale el id de la ruta. */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ProveedorDTO {

    private Integer idProveedor;

    @NotBlank(message = "Escriba el nombre del proveedor")
    @Size(max = 100, message = "El nombre del proveedor tiene hasta 100 caracteres")
    private String nombreProveedor;

    @Pattern(regexp = "^\\s*$|^[0-9]{7,15}$", message = "El teléfono debe tener entre 7 y 15 números")
    private String telefono;

    @Pattern(regexp = "^\\s*$|^[0-9]{13}$", message = "El RUC debe tener 13 números")
    private String ruc;

    private Boolean activo;
}
