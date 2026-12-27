package ec.edu.uteq.sigemi.modelo;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import lombok.AccessLevel;
import lombok.Getter;
import lombok.Setter;
import org.hibernate.annotations.DynamicUpdate;

/**
 * Producto del minimarket. No se elimina: se desactiva (RN-11).
 *
 * <p>@DynamicUpdate es necesario: actualiza solo las columnas que cambian. Sin él, cada cambio de stock
 * activaría el disparador de paquetes (A9, F10), que bloquea también el paquete y causa interbloqueos.
 */
@Entity
@DynamicUpdate
@Table(name = "producto")
@Getter
@Setter
public class Producto {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "id_producto")
    @Setter(AccessLevel.NONE)
    private Integer idProducto;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "id_categoria", nullable = false)
    private Categoria categoria;

    /** Paquete del que sale este producto suelto; es nulo si no es suelto (RN-04). */
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "id_producto_paquete")
    private Producto productoPaquete;

    @Column(name = "codigo_barras", nullable = false, length = 30)
    private String codigoBarras;

    @Column(name = "nombre_producto", nullable = false, length = 100)
    private String nombreProducto;

    @Column(name = "costo", nullable = false, precision = 10, scale = 2)
    private BigDecimal costo;

    @Column(name = "precio_venta", nullable = false, precision = 10, scale = 2)
    private BigDecimal precioVenta;

    @Column(name = "stock", nullable = false)
    private Integer stock = 0;

    @Column(name = "stock_minimo", nullable = false)
    private Integer stockMinimo = 5;

    @Column(name = "unidades_por_paquete")
    private Integer unidadesPorPaquete;

    @Column(name = "activo", nullable = false)
    private Boolean activo = true;

    /** Indica si el producto entra en la alerta de stock bajo (RF-14). */
    public boolean tieneStockBajo() {
        return stock <= stockMinimo;
    }

    public boolean esSuelto() {
        return productoPaquete != null;
    }

    /**
     * Resta unidades del stock.
     *
     * @throws IllegalStateException si no alcanza; el servicio lo revisa antes para avisar al usuario (RN-03)
     */
    public void descontarStock(int cantidad) {
        exigirCantidadPositiva(cantidad);
        if (cantidad > stock) {
            throw new IllegalStateException("Stock insuficiente de " + nombreProducto + ": hay " + stock);
        }
        stock -= cantidad;
    }

    public void aumentarStock(int cantidad) {
        exigirCantidadPositiva(cantidad);
        stock = Math.addExact(stock, cantidad);
    }

    private static void exigirCantidadPositiva(int cantidad) {
        if (cantidad <= 0) {
            throw new IllegalArgumentException("La cantidad debe ser mayor que cero");
        }
    }
}
