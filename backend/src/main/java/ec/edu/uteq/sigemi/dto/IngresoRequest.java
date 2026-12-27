package ec.edu.uteq.sigemi.dto;

import jakarta.validation.Valid;
import jakarta.validation.constraints.Digits;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.PastOrPresent;
import jakarta.validation.constraints.PositiveOrZero;
import jakarta.validation.constraints.Size;
import java.math.BigDecimal;
import java.time.LocalDate;
import java.util.List;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Factura de mercadería que se va a registrar (RF-10). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class IngresoRequest {

    @NotNull(message = "Elija el proveedor")
    private Integer idProveedor;

    @NotBlank(message = "Escriba el número de la factura")
    @Size(max = 20, message = "El número de la factura tiene hasta 20 caracteres")
    private String numeroFactura;

    @NotNull(message = "Escriba la fecha de la factura")
    @PastOrPresent(message = "La fecha de la factura no puede ser futura")
    private LocalDate fechaFactura;

    @NotNull(message = "Escriba el total de la factura")
    @PositiveOrZero(message = "El total de la factura no puede ser negativo")
    @Digits(integer = 8, fraction = 2, message = "El total de la factura tiene hasta 2 decimales")
    private BigDecimal totalIngreso;

    @NotEmpty(message = "Agregue al menos un producto")
    private List<@NotNull(message = "Hay una línea vacía") @Valid LineaIngresoRequest> lineas;
}
