package ec.edu.uteq.sigemi.repositorio;

import ec.edu.uteq.sigemi.modelo.NombreRol;
import ec.edu.uteq.sigemi.modelo.Usuario;
import java.util.List;
import java.util.Optional;
import org.springframework.data.jpa.repository.JpaRepository;

/** Consultas de usuarios (D1). */
public interface UsuarioRepository extends JpaRepository<Usuario, Integer> {

    /** Usuario que inicia sesión (AR-1). */
    Optional<Usuario> findByNombreUsuario(String nombreUsuario);

    boolean existsByRolNombreRolAndActivoTrue(NombreRol nombreRol);

    /** Cuenta los usuarios activos de un rol, para no quedarse sin administrador (A9, F15). */
    long countByRolNombreRolAndActivoTrue(NombreRol nombreRol);

    List<Usuario> findAllByOrderByNombreCompletoAsc();
}
