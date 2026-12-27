package ec.edu.uteq.sigemi.repositorio;

import ec.edu.uteq.sigemi.modelo.EstadoSolicitud;
import ec.edu.uteq.sigemi.modelo.ProductoSolicitado;
import jakarta.persistence.LockModeType;
import java.util.List;
import java.util.Optional;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Lock;

/** Consultas de productos solicitados (D8). */
public interface SolicitudRepository extends JpaRepository<ProductoSolicitado, Integer> {

    /**
     * Solicitud del mismo producto, para sumarle un pedido en lugar de repetirla (IN-6).
     *
     * <p>La bloquea para que dos pedidos a la vez no cuenten como uno. Exige una transacción abierta.
     */
    @Lock(LockModeType.PESSIMISTIC_WRITE)
    Optional<ProductoSolicitado> findFirstByDescripcionProductoIgnoreCaseAndEstadoSolicitudOrderByIdSolicitud(
            String descripcion, EstadoSolicitud estado);

    List<ProductoSolicitado> findByEstadoSolicitudOrderByNumeroSolicitudesDesc(EstadoSolicitud estado);
}
