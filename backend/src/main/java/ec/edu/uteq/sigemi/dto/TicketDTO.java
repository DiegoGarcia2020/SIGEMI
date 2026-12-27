package ec.edu.uteq.sigemi.dto;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Ticket de una venta. La pantalla le agrega «Documento no tributario» (RF-20, RN-12). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class TicketDTO {

    private Integer idVenta;
    private LocalDateTime fechaVenta;
    private String cajero;
    private List<LineaTicketDTO> lineas;
    private BigDecimal totalVenta;
    private BigDecimal montoRecibido;
    private BigDecimal cambio;
    private String referenciaTransferencia;
}
