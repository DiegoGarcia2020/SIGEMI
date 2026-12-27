package ec.edu.uteq.sigemi.dto;

import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Producto que se vende. El precio lo pone el servidor (RN-05). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class LineaVentaRequest {

    @NotNull(message = "Elija el producto")
    private Integer idProducto;

    @NotNull(message = "Escriba la cantidad")
    @Positive(message = "La cantidad debe ser mayor que cero")
    private Integer cantidad;
}
