package ec.edu.uteq.sigemi.dto;

import jakarta.validation.constraints.Digits;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.PositiveOrZero;
import java.math.BigDecimal;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Monto con el que se abre la caja (RF-22). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class AperturaCajaRequest {

    @NotNull(message = "Escriba el monto inicial")
    @PositiveOrZero(message = "El monto inicial no puede ser negativo")
    @Digits(integer = 8, fraction = 2, message = "El monto inicial tiene hasta 2 decimales")
    private BigDecimal montoInicial;
}
