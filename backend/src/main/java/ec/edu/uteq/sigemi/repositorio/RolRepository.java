package ec.edu.uteq.sigemi.repositorio;

import ec.edu.uteq.sigemi.modelo.NombreRol;
import ec.edu.uteq.sigemi.modelo.Rol;
import java.util.Optional;
import org.springframework.data.jpa.repository.JpaRepository;

/** Consultas de roles (D1). */
public interface RolRepository extends JpaRepository<Rol, Integer> {

    Optional<Rol> findByNombreRol(NombreRol nombreRol);
}
