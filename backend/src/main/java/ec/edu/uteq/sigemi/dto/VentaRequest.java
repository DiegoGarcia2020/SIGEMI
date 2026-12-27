package ec.edu.uteq.sigemi.dto;

import ec.edu.uteq.sigemi.modelo.FormaPago;
import jakarta.validation.Valid;
import jakarta.validation.constraints.Digits;
import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.PositiveOrZero;
import jakarta.validation.constraints.Size;
import java.math.BigDecimal;
import java.util.List;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Venta que confirma el cajero (RF-16 a RF-19). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class VentaRequest {

    @NotNull(message = "Elija la forma de pago")
    private FormaPago formaPago;

    @PositiveOrZero(message = "El monto recibido no puede ser negativo")
    @Digits(integer = 8, fraction = 2, message = "El monto recibido tiene hasta 2 decimales")
    private BigDecimal montoRecibido;

    @Size(max = 30, message = "El número de comprobante tiene hasta 30 caracteres")
    private String referenciaTransferencia;

    private Boolean transferenciaConfirmada;

    @NotEmpty(message = "Agregue al menos un producto")
    private List<@NotNull(message = "Hay una línea vacía") @Valid LineaVentaRequest> lineas;
}
