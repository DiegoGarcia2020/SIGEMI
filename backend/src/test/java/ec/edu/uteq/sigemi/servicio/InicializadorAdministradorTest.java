package ec.edu.uteq.sigemi.servicio;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.mockito.Mockito.mock;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.verifyNoInteractions;
import static org.mockito.Mockito.when;

import ec.edu.uteq.sigemi.dto.UsuarioRequest;
import ec.edu.uteq.sigemi.modelo.NombreRol;
import ec.edu.uteq.sigemi.repositorio.UsuarioRepository;
import org.junit.jupiter.api.Test;
import org.mockito.ArgumentCaptor;

class InicializadorAdministradorTest {

    private final UsuarioRepository usuarioRepository = mock(UsuarioRepository.class);
    private final UsuarioService usuarioService = mock(UsuarioService.class);

    @Test
    void run_sinAdministrador_creaAdmin() {
        new InicializadorAdministrador(usuarioRepository, usuarioService, "clave-inicial").run();

        ArgumentCaptor<UsuarioRequest> datos = ArgumentCaptor.forClass(UsuarioRequest.class);
        verify(usuarioService).crear(datos.capture());
        assertEquals("admin", datos.getValue().getNombreUsuario());
        assertEquals(NombreRol.ADMINISTRADOR, datos.getValue().getRol());
    }

    @Test
    void run_yaHayAdministrador_noCreaOtro() {
        when(usuarioRepository.existsByRolNombreRolAndActivoTrue(NombreRol.ADMINISTRADOR)).thenReturn(true);

        new InicializadorAdministrador(usuarioRepository, usuarioService, "clave-inicial").run();

        verifyNoInteractions(usuarioService);
    }

    @Test
    void run_sinContrasenaConfigurada_noCreaUnaCuentaInsegura() {
        new InicializadorAdministrador(usuarioRepository, usuarioService, "").run();

        verifyNoInteractions(usuarioService);
    }
}
