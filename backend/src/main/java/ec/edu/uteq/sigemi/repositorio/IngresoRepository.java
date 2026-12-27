package ec.edu.uteq.sigemi.repositorio;

import ec.edu.uteq.sigemi.modelo.Ingreso;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Optional;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;
import org.springframework.data.repository.query.Param;

/** Consultas de ingresos de mercadería (D4). */
public interface IngresoRepository extends JpaRepository<Ingreso, Integer> {

    boolean existsByProveedorIdProveedorAndNumeroFactura(Integer idProveedor, String numeroFactura);

    /** Ingresos desde una fecha y antes de otra, del más reciente al más antiguo (IN-3). */
    @Query("""
            select i from Ingreso i
            join fetch i.proveedor
            where i.fechaRegistro >= :desde and i.fechaRegistro < :hasta
            order by i.fechaRegistro desc, i.idIngreso desc
            """)
    List<Ingreso> listarPorPeriodo(@Param("desde") LocalDateTime desde, @Param("hasta") LocalDateTime hasta);

    /**
     * Costo que debe quedar en un producto al anular un ingreso, o vacío si no cambia (RF-11; A9, E02).
     *
     * <p>Se llama después de marcar el ingreso como anulado y con el producto bloqueado.
     */
    @Query(nativeQuery = true, value = """
            SELECT d.costo_anterior
              FROM detalle_ingreso d
              JOIN ingreso i ON i.id_ingreso = d.id_ingreso
             WHERE d.id_producto = :idProducto
               AND NOT EXISTS (
                   SELECT 1
                     FROM detalle_ingreso d2
                     JOIN ingreso i2 ON i2.id_ingreso = d2.id_ingreso
                    WHERE d2.id_producto = :idProducto
                      AND i2.estado_ingreso = 'REGISTRADO'
                      AND (i2.fecha_registro, i2.id_ingreso) >= (i.fecha_registro, i.id_ingreso))
               AND NOT EXISTS (
                   SELECT 1
                     FROM detalle_ingreso d3
                     JOIN ingreso i3 ON i3.id_ingreso = d3.id_ingreso
                     JOIN ingreso a ON a.id_ingreso = :idIngreso
                    WHERE d3.id_producto = :idProducto
                      AND i3.estado_ingreso = 'REGISTRADO'
                      AND (i3.fecha_registro, i3.id_ingreso) > (a.fecha_registro, a.id_ingreso))
             ORDER BY i.fecha_registro, i.id_ingreso
             LIMIT 1
            """)
    Optional<BigDecimal> costoARestaurar(
            @Param("idProducto") Integer idProducto, @Param("idIngreso") Integer idIngreso);
}
