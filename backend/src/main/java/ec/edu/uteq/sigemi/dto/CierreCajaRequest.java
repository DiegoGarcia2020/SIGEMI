package ec.edu.uteq.sigemi.dto;

import jakarta.validation.constraints.Digits;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.PositiveOrZero;
import java.math.BigDecimal;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Efectivo que contó el administrador al cerrar la caja (RF-23). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CierreCajaRequest {

    @NotNull(message = "Escriba el efectivo contado")
    @PositiveOrZero(message = "El efectivo contado no puede ser negativo")
    @Digits(integer = 8, fraction = 2, message = "El efectivo contado tiene hasta 2 decimales")
    private BigDecimal efectivoContado;
}
