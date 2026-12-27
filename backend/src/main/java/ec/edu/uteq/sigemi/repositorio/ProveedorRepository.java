package ec.edu.uteq.sigemi.repositorio;

import ec.edu.uteq.sigemi.modelo.Proveedor;
import java.util.List;
import org.springframework.data.jpa.repository.JpaRepository;

/** Consultas de proveedores (D3). */
public interface ProveedorRepository extends JpaRepository<Proveedor, Integer> {

    List<Proveedor> findByActivoTrueOrderByNombreProveedorAsc();
}
