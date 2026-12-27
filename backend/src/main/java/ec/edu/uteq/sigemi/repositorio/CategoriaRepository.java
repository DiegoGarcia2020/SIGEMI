package ec.edu.uteq.sigemi.repositorio;

import ec.edu.uteq.sigemi.modelo.Categoria;
import java.util.List;
import org.springframework.data.jpa.repository.JpaRepository;

/** Consultas de categorías (D2). */
public interface CategoriaRepository extends JpaRepository<Categoria, Integer> {

    List<Categoria> findByActivoTrueOrderByNombreCategoriaAsc();

    boolean existsByNombreCategoriaIgnoreCase(String nombre);
}
