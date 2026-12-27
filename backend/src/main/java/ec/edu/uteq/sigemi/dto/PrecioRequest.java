package ec.edu.uteq.sigemi.dto;

import jakarta.validation.constraints.Digits;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import java.math.BigDecimal;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Precio de venta nuevo de un producto (RF-08, RN-02). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class PrecioRequest {

    static final String OBLIGATORIO = "Escriba el precio de venta";
    static final String POSITIVO = "El precio de venta debe ser mayor que cero";
    static final String DECIMALES = "El precio de venta tiene hasta 2 decimales";

    @NotNull(message = OBLIGATORIO)
    @Positive(message = POSITIVO)
    @Digits(integer = 8, fraction = 2, message = DECIMALES)
    private BigDecimal precioVenta;
}
