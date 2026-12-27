package ec.edu.uteq.sigemi.repositorio;

import ec.edu.uteq.sigemi.modelo.Producto;
import jakarta.persistence.LockModeType;
import java.util.List;
import java.util.Optional;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Lock;
import org.springframework.data.jpa.repository.Query;
import org.springframework.data.repository.query.Param;

/** Consultas de productos (D2). */
public interface ProductoRepository extends JpaRepository<Producto, Integer> {

    Optional<Producto> findByCodigoBarrasAndActivoTrue(String codigoBarras);

    /**
     * Busca hasta 20 productos activos por una parte del nombre o por el código exacto (RF-07). Trae el paquete en la misma consulta.
     *
     * @param texto lo que escribió el usuario; el servicio escapa antes los caracteres %, _ y \
     */
    @Query("""
            select p from Producto p
            left join fetch p.productoPaquete
            where p.activo
              and (p.codigoBarras = :texto
                   or p.nombreProducto ilike concat('%', :texto, '%') escape '\\')
            order by p.nombreProducto
            limit 20
            """)
    List<Producto> buscar(@Param("texto") String texto);

    /**
     * Bloquea los productos, siempre en orden de id, antes de cambiar su stock o su costo (A9, E12).
     *
     * <p>Exige una transacción abierta. Debe ser la primera lectura de esos productos en la transacción:
     * si ya se leyeron, Hibernate devuelve los objetos que tenía, con el stock anterior al bloqueo.
     */
    @Lock(LockModeType.PESSIMISTIC_WRITE)
    @Query("select p from Producto p where p.idProducto in :ids order by p.idProducto")
    List<Producto> bloquearParaActualizar(@Param("ids") List<Integer> ids);

    /**
     * Id del paquete de un producto suelto, o vacío si no es suelto.
     *
     * <p>Sirve para saber qué bloquear antes de abrir un paquete sin cargar el producto (ver el método anterior).
     */
    @Query("select p.productoPaquete.idProducto from Producto p where p.idProducto = :idProducto")
    Optional<Integer> buscarIdPaquete(@Param("idProducto") Integer idProducto);

    /** Productos activos con stock igual o menor al mínimo (RF-14). */
    @Query(nativeQuery = true, value = """
            SELECT p.*
              FROM producto p
              JOIN vw_productos_stock_bajo v ON v.id_producto = p.id_producto
             ORDER BY p.nombre_producto
            """)
    List<Producto> buscarStockBajo();
}
