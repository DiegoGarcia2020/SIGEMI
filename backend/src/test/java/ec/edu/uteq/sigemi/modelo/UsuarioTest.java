package ec.edu.uteq.sigemi.modelo;

import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertTrue;

import org.junit.jupiter.api.Test;

class UsuarioTest {

    @Test
    void esAdministrador_segunElRol_distingueAlCajero() {
        assertTrue(usuarioConRol(NombreRol.ADMINISTRADOR).esAdministrador());
        assertFalse(usuarioConRol(NombreRol.CAJERO).esAdministrador());
    }

    private static Usuario usuarioConRol(NombreRol nombreRol) {
        Rol rol = new Rol();
        rol.setNombreRol(nombreRol);
        Usuario usuario = new Usuario();
        usuario.setRol(rol);
        return usuario;
    }
}
