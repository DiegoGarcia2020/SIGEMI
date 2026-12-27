package ec.edu.uteq.sigemi.repositorio;

import ec.edu.uteq.sigemi.modelo.Venta;
import java.util.List;
import org.springframework.data.jpa.repository.JpaRepository;

/** Consultas de ventas (D6). */
public interface VentaRepository extends JpaRepository<Venta, Integer> {

    /** Ventas de una caja, de la más reciente a la más antigua (VC-6). */
    List<Venta> findByCajaIdCajaOrderByFechaVentaDesc(Integer idCaja);
}
