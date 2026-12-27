package ec.edu.uteq.sigemi.dto;

import java.math.BigDecimal;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/** Producto completo, con el costo. Solo para el administrador (RTF-10, H02). */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ProductoDetalleDTO {

    private Integer idProducto;
    private String codigoBarras;
    private String nombreProducto;
    private Integer idCategoria;
    private String categoria;
    private BigDecimal costo;
    private BigDecimal precioVenta;
    private Integer stock;
    private Integer stockMinimo;
    private Integer idProductoPaquete;
    private Integer unidadesPorPaquete;
    private Boolean activo;
}
