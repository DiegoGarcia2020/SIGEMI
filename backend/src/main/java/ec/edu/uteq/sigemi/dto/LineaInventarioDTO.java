package ec.edu.uteq.sigemi.dto;

import java.math.BigDecimal;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Producto activo en el reporte de inventario (RF-27). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class LineaInventarioDTO {

    private String codigoBarras;
    private String nombreProducto;
    private String categoria;
    private Integer stock;
    private Integer stockMinimo;
    private BigDecimal costo;
    private BigDecimal valorInventario;
    private boolean stockBajo;
}
