package ec.edu.uteq.sigemi.dto;

import java.math.BigDecimal;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * Producto para la caja. No lleva el costo: el cajero no debe verlo (RTF-10, H02).
 *
 * <p>Los datos del paquete son nulos si el producto no se vende suelto. Con ellos la caja sabe si puede
 * ofrecer abrir un paquete (RF-13).
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ProductoDTO {

    private Integer idProducto;
    private String codigoBarras;
    private String nombreProducto;
    private String categoria;
    private BigDecimal precioVenta;
    private Integer stock;
    private boolean stockBajo;
    private Integer idProductoPaquete;
    private Integer unidadesPorPaquete;
    private Integer stockPaquete;
}
