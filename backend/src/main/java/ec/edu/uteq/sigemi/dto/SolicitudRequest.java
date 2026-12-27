package ec.edu.uteq.sigemi.dto;

import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.Size;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Producto que pidió un cliente y no hay (RF-15). El id solo se envía si está en el catálogo. */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class SolicitudRequest {

    @NotBlank(message = "Escriba el producto solicitado")
    @Size(max = 100, message = "El producto solicitado tiene hasta 100 caracteres")
    private String descripcionProducto;

    private Integer idProducto;
}
