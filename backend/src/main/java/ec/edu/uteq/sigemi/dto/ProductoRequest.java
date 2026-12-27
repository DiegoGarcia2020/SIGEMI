package ec.edu.uteq.sigemi.dto;

import jakarta.validation.constraints.Digits;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import jakarta.validation.constraints.PositiveOrZero;
import jakarta.validation.constraints.Size;
import java.math.BigDecimal;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Datos para crear o editar un producto (RF-06). El stock no se edita aquí: cambia con ingresos y ventas. */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ProductoRequest {

    @NotBlank(message = "Escriba el código del producto")
    @Size(max = 30, message = "El código tiene hasta 30 caracteres")
    private String codigoBarras;

    @NotBlank(message = "Escriba el nombre del producto")
    @Size(max = 100, message = "El nombre del producto tiene hasta 100 caracteres")
    private String nombreProducto;

    @NotNull(message = "Elija la categoría")
    private Integer idCategoria;

    @NotNull(message = "Escriba el costo")
    @PositiveOrZero(message = "El costo no puede ser negativo")
    @Digits(integer = 8, fraction = 2, message = "El costo tiene hasta 2 decimales")
    private BigDecimal costo;

    @NotNull(message = PrecioRequest.OBLIGATORIO)
    @Positive(message = PrecioRequest.POSITIVO)
    @Digits(integer = 8, fraction = 2, message = PrecioRequest.DECIMALES)
    private BigDecimal precioVenta;

    @PositiveOrZero(message = "El stock mínimo no puede ser negativo")
    private Integer stockMinimo;

    private Integer idProductoPaquete;

    private Integer unidadesPorPaquete;
}
