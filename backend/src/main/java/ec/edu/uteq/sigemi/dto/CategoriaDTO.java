package ec.edu.uteq.sigemi.dto;

import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.Size;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Categoría de productos (RF-05). Al guardar, el id de la ruta es el que vale, no el de estos datos. */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CategoriaDTO {

    private Integer idCategoria;

    @NotBlank(message = "Escriba el nombre de la categoría")
    @Size(max = 50, message = "El nombre de la categoría tiene hasta 50 caracteres")
    private String nombreCategoria;

    private Boolean activo;
}
