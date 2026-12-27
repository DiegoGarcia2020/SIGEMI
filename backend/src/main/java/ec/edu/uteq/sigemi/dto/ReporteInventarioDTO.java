package ec.edu.uteq.sigemi.dto;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Reporte de inventario en el momento de consultarlo (RF-27). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ReporteInventarioDTO {

    private LocalDateTime fechaCorte;
    private BigDecimal valorTotal;
    private Integer productosStockBajo;
    private Integer bajasDelMes;
    private List<LineaInventarioDTO> lineas;
}
