package ec.edu.uteq.sigemi.servicio;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertNotNull;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.verifyNoInteractions;
import static org.mockito.Mockito.when;

import ec.edu.uteq.sigemi.dto.ActualizacionUsuarioRequest;
import ec.edu.uteq.sigemi.dto.UsuarioDTO;
import ec.edu.uteq.sigemi.dto.UsuarioRequest;
import ec.edu.uteq.sigemi.modelo.NombreRol;
import ec.edu.uteq.sigemi.modelo.Rol;
import ec.edu.uteq.sigemi.modelo.Usuario;
import ec.edu.uteq.sigemi.repositorio.RolRepository;
import ec.edu.uteq.sigemi.repositorio.UsuarioRepository;
import java.util.Date;
import java.util.List;
import java.util.Optional;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.ArgumentCaptor;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.security.core.authority.AuthorityUtils;
import org.springframework.security.core.session.SessionInformation;
import org.springframework.security.core.session.SessionRegistry;
import org.springframework.security.core.userdetails.UserDetails;
import org.springframework.security.core.userdetails.UsernameNotFoundException;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.test.util.ReflectionTestUtils;

@ExtendWith(MockitoExtension.class)
class UsuarioServiceTest {

    @Mock
    private UsuarioRepository usuarioRepository;

    @Mock
    private RolRepository rolRepository;

    @Mock
    private PasswordEncoder passwordEncoder;

    @Mock
    private SessionRegistry sessionRegistry;

    @InjectMocks
    private UsuarioService usuarioService;

    @Test
    void loadUserByUsername_usuarioActivo_devuelveSuRol() {
        when(usuarioRepository.findByNombreUsuario("ana")).thenReturn(Optional.of(crearUsuario()));

        UserDetails usuario = usuarioService.loadUserByUsername("ana");

        assertEquals("ana", usuario.getUsername());
        assertTrue(usuario.isEnabled());
        assertTrue(AuthorityUtils.authorityListToSet(usuario.getAuthorities()).contains("ROLE_CAJERO"));
        assertFalse(usuario.toString().contains("hash-secreto"));
    }

    @Test
    void loadUserByUsername_usuarioDesactivado_noLoCarga() {
        Usuario usuario = crearUsuario();
        usuario.setActivo(false);
        when(usuarioRepository.findByNombreUsuario("ana")).thenReturn(Optional.of(usuario));

        assertThrows(UsernameNotFoundException.class, () -> usuarioService.loadUserByUsername("ana"));
    }

    @Test
    void loadUserByUsername_usuarioInexistente_noLoCarga() {
        when(usuarioRepository.findByNombreUsuario("nadie")).thenReturn(Optional.empty());

        assertThrows(UsernameNotFoundException.class, () -> usuarioService.loadUserByUsername("nadie"));
    }

    @Test
    void registrarAcceso_usuarioExistente_guardaLaFecha() {
        Usuario usuario = crearUsuario();
        when(usuarioRepository.findByNombreUsuario("ana")).thenReturn(Optional.of(usuario));

        usuarioService.registrarAcceso("ana");

        assertNotNull(usuario.getUltimoAcceso());
    }

    @Test
    void registrarAcceso_usuarioInexistente_lanzaError() {
        when(usuarioRepository.findByNombreUsuario("nadie")).thenReturn(Optional.empty());

        assertThrows(RecursoNoEncontradoException.class, () -> usuarioService.registrarAcceso("nadie"));
    }

    @Test
    void crear_datosValidos_cifraLaContrasena() {
        when(rolRepository.findByNombreRol(NombreRol.CAJERO)).thenReturn(Optional.of(crearRol(NombreRol.CAJERO)));
        when(passwordEncoder.encode("clave-larga")).thenReturn("cifrada");
        when(usuarioRepository.saveAndFlush(any())).thenAnswer(llamada -> llamada.getArgument(0));

        UsuarioDTO creado = usuarioService.crear(
                new UsuarioRequest(" ana ", "Ana Prueba", NombreRol.CAJERO, "clave-larga"));

        ArgumentCaptor<Usuario> guardado = ArgumentCaptor.forClass(Usuario.class);
        verify(usuarioRepository).saveAndFlush(guardado.capture());
        assertEquals("cifrada", guardado.getValue().getContrasenaHash());
        assertEquals("ana", creado.getNombreUsuario());
        assertTrue(creado.getActivo());
    }

    @Test
    void crear_nombreRepetido_lanzaReglaNegocio() {
        Usuario existente = conId(crearUsuario(), 7);
        when(usuarioRepository.findByNombreUsuario("ana")).thenReturn(Optional.of(existente));
        UsuarioRequest datos = new UsuarioRequest("ana", "Otra Ana", NombreRol.CAJERO, "clave-larga");

        assertThrows(ReglaNegocioException.class, () -> usuarioService.crear(datos));
        verify(usuarioRepository, never()).saveAndFlush(any());
    }

    @Test
    void cambiarContrasena_masDe72Bytes_lanzaReglaNegocio() {
        when(usuarioRepository.findById(7)).thenReturn(Optional.of(crearUsuario()));
        String conTildes = "á".repeat(40);

        assertThrows(ReglaNegocioException.class, () -> usuarioService.cambiarContrasena(7, conTildes));
    }

    @Test
    void cambiarContrasena_usuarioConSesion_laCierra() {
        SessionInformation sesion = prepararSesionDe(7);
        when(usuarioRepository.findById(7)).thenReturn(Optional.of(conId(crearUsuario(), 7)));

        usuarioService.cambiarContrasena(7, "clave-nueva");

        assertTrue(sesion.isExpired());
    }

    @Test
    void actualizar_cambiaElRol_cierraSusSesiones() {
        SessionInformation sesion = prepararSesionDe(7);
        when(usuarioRepository.findById(7)).thenReturn(Optional.of(conId(crearUsuario(), 7)));
        when(rolRepository.findByNombreRol(NombreRol.ADMINISTRADOR))
                .thenReturn(Optional.of(crearRol(NombreRol.ADMINISTRADOR)));

        UsuarioDTO actualizado = usuarioService.actualizar(
                7, new ActualizacionUsuarioRequest("ana", "Ana Prueba", NombreRol.ADMINISTRADOR));

        assertEquals(NombreRol.ADMINISTRADOR, actualizado.getRol());
        assertTrue(sesion.isExpired());
    }

    @Test
    void actualizar_mismoRol_conservaSusSesiones() {
        when(usuarioRepository.findById(7)).thenReturn(Optional.of(conId(crearUsuario(), 7)));
        when(rolRepository.findByNombreRol(NombreRol.CAJERO)).thenReturn(Optional.of(crearRol(NombreRol.CAJERO)));

        usuarioService.actualizar(7, new ActualizacionUsuarioRequest("ana", "Ana María", NombreRol.CAJERO));

        verifyNoInteractions(sessionRegistry);
    }

    @Test
    void actualizar_quitaElRolAlUltimoAdministrador_lanzaReglaNegocio() {
        prepararUltimoAdministrador();
        ActualizacionUsuarioRequest datos = new ActualizacionUsuarioRequest("ana", "Ana Prueba", NombreRol.CAJERO);

        assertThrows(ReglaNegocioException.class, () -> usuarioService.actualizar(7, datos));
    }

    @Test
    void desactivar_ultimoAdministrador_lanzaReglaNegocioYSigueActivo() {
        Usuario administrador = prepararUltimoAdministrador();

        assertThrows(ReglaNegocioException.class, () -> usuarioService.desactivar(7));
        assertTrue(administrador.getActivo());
    }

    @Test
    void desactivar_cajero_loDesactivaYCierraSusSesiones() {
        SessionInformation sesion = prepararSesionDe(7);
        Usuario usuario = conId(crearUsuario(), 7);
        when(usuarioRepository.findById(7)).thenReturn(Optional.of(usuario));

        usuarioService.desactivar(7);

        assertFalse(usuario.getActivo());
        assertTrue(sesion.isExpired());
    }

    @Test
    void desactivar_usuarioInexistente_lanzaNoEncontrado() {
        when(usuarioRepository.findById(7)).thenReturn(Optional.empty());

        assertThrows(RecursoNoEncontradoException.class, () -> usuarioService.desactivar(7));
    }

    @Test
    void listar_usuarios_noIncluyeElHash() {
        when(usuarioRepository.findAllByOrderByNombreCompletoAsc()).thenReturn(List.of(crearUsuario()));

        List<UsuarioDTO> usuarios = usuarioService.listar();

        assertEquals(1, usuarios.size());
        assertFalse(usuarios.toString().contains("hash-secreto"));
    }

    private SessionInformation prepararSesionDe(Integer idUsuario) {
        UsuarioAutenticado principal = new UsuarioAutenticado(
                idUsuario, "ana", "Ana Prueba", "hash-secreto", NombreRol.CAJERO, true);
        SessionInformation sesion = new SessionInformation(principal, "sesion-1", new Date());
        when(sessionRegistry.getAllPrincipals()).thenReturn(List.of(principal));
        when(sessionRegistry.getAllSessions(principal, false)).thenReturn(List.of(sesion));
        return sesion;
    }

    private Usuario prepararUltimoAdministrador() {
        Usuario administrador = conId(crearUsuario(), 7);
        administrador.setRol(crearRol(NombreRol.ADMINISTRADOR));
        when(usuarioRepository.findById(7)).thenReturn(Optional.of(administrador));
        when(usuarioRepository.countByRolNombreRolAndActivoTrue(NombreRol.ADMINISTRADOR)).thenReturn(1L);
        return administrador;
    }

    private static Usuario conId(Usuario usuario, Integer idUsuario) {
        ReflectionTestUtils.setField(usuario, "idUsuario", idUsuario);
        return usuario;
    }

    private static Rol crearRol(NombreRol nombreRol) {
        Rol rol = new Rol();
        rol.setNombreRol(nombreRol);
        return rol;
    }

    private static Usuario crearUsuario() {
        Usuario usuario = new Usuario();
        usuario.setRol(crearRol(NombreRol.CAJERO));
        usuario.setNombreUsuario("ana");
        usuario.setNombreCompleto("Ana Prueba");
        usuario.setContrasenaHash("hash-secreto");
        return usuario;
    }
}
