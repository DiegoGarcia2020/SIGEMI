package ec.edu.uteq.sigemi.dto;

import java.math.BigDecimal;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Línea del ticket. */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class LineaTicketDTO {

    private String nombreProducto;
    private Integer cantidad;
    private BigDecimal precioUnitario;
    private BigDecimal subtotal;
}
