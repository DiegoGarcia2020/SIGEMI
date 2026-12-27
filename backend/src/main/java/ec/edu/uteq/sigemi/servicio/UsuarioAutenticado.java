package ec.edu.uteq.sigemi.servicio;

import ec.edu.uteq.sigemi.modelo.NombreRol;
import java.util.Collection;
import java.util.List;
import org.springframework.security.core.GrantedAuthority;
import org.springframework.security.core.authority.SimpleGrantedAuthority;
import org.springframework.security.core.userdetails.UserDetails;

/** Usuario guardado en la sesión. Los controladores lo reciben con @AuthenticationPrincipal (A11, C2). */
public record UsuarioAutenticado(
        Integer idUsuario,
        String nombreUsuario,
        String nombreCompleto,
        String contrasenaHash,
        NombreRol rol,
        boolean activo) implements UserDetails {

    @Override
    public Collection<? extends GrantedAuthority> getAuthorities() {
        return List.of(new SimpleGrantedAuthority("ROLE_" + rol.name()));
    }

    @Override
    public String getUsername() {
        return nombreUsuario;
    }

    @Override
    public String getPassword() {
        return contrasenaHash;
    }

    @Override
    public boolean isEnabled() {
        return activo;
    }

    /** Sin el hash de la contraseña, para que no llegue a los registros (RNF-09). */
    @Override
    public String toString() {
        return "UsuarioAutenticado[idUsuario=" + idUsuario + ", rol=" + rol + "]";
    }
}
