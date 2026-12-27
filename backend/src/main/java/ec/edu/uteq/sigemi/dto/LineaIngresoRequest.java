package ec.edu.uteq.sigemi.dto;

import jakarta.validation.constraints.Digits;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import jakarta.validation.constraints.PositiveOrZero;
import java.math.BigDecimal;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Producto recibido en una factura (RF-10). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class LineaIngresoRequest {

    @NotNull(message = "Elija el producto")
    private Integer idProducto;

    @NotNull(message = "Escriba la cantidad")
    @Positive(message = "La cantidad debe ser mayor que cero")
    private Integer cantidad;

    @NotNull(message = "Escriba el costo unitario")
    @PositiveOrZero(message = "El costo unitario no puede ser negativo")
    @Digits(integer = 8, fraction = 2, message = "El costo unitario tiene hasta 2 decimales")
    private BigDecimal costoUnitario;
}
