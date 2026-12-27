package ec.edu.uteq.sigemi.dto;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Producto que se está acabando (RF-14). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class StockBajoDTO {

    private Integer idProducto;
    private String nombreProducto;
    private String categoria;
    private Integer stock;
    private Integer stockMinimo;
}
