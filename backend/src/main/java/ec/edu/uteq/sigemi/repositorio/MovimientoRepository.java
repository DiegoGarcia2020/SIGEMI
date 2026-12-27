package ec.edu.uteq.sigemi.repositorio;

import ec.edu.uteq.sigemi.modelo.MovimientoInventario;
import org.springframework.data.jpa.repository.JpaRepository;

/** Movimientos de inventario (D5). Solo se guardan: ningún proceso los consulta (RTF-10, H04). */
public interface MovimientoRepository extends JpaRepository<MovimientoInventario, Integer> {
}
