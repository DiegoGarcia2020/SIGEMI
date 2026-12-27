package ec.edu.uteq.sigemi.dto;

import ec.edu.uteq.sigemi.modelo.EstadoVenta;
import ec.edu.uteq.sigemi.modelo.FormaPago;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Venta registrada (RF-19, RF-21). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class VentaDTO {

    private Integer idVenta;
    private LocalDateTime fechaVenta;
    private BigDecimal totalVenta;
    private FormaPago formaPago;
    private String referenciaTransferencia;
    private BigDecimal cambio;
    private EstadoVenta estadoVenta;
}
