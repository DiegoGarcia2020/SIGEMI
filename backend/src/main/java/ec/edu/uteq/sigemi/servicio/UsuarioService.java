package ec.edu.uteq.sigemi.servicio;

import ec.edu.uteq.sigemi.dto.ActualizacionUsuarioRequest;
import ec.edu.uteq.sigemi.dto.UsuarioDTO;
import ec.edu.uteq.sigemi.dto.UsuarioRequest;
import ec.edu.uteq.sigemi.modelo.NombreRol;
import ec.edu.uteq.sigemi.modelo.Rol;
import ec.edu.uteq.sigemi.modelo.Usuario;
import ec.edu.uteq.sigemi.repositorio.RolRepository;
import ec.edu.uteq.sigemi.repositorio.UsuarioRepository;
import java.nio.charset.StandardCharsets;
import java.time.LocalDateTime;
import java.util.List;
import lombok.RequiredArgsConstructor;
import org.springframework.security.core.session.SessionInformation;
import org.springframework.security.core.session.SessionRegistry;
import org.springframework.security.core.userdetails.UserDetails;
import org.springframework.security.core.userdetails.UserDetailsService;
import org.springframework.security.core.userdetails.UsernameNotFoundException;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

/** Usuarios y acceso al sistema (AR-1 y AR-2). */
@Service
@RequiredArgsConstructor
public class UsuarioService implements UserDetailsService {

    private static final int MAXIMO_BYTES_BCRYPT = 72;

    private final UsuarioRepository usuarioRepository;
    private final RolRepository rolRepository;
    private final PasswordEncoder passwordEncoder;
    private final SessionRegistry sessionRegistry;

    /**
     * Carga el usuario que quiere iniciar sesión (RF-01). La llama Spring Security.
     *
     * @throws UsernameNotFoundException si no existe o está desactivado; la pantalla no distingue el motivo
     */
    @Override
    @Transactional(readOnly = true)
    public UserDetails loadUserByUsername(String nombreUsuario) {
        return usuarioRepository.findByNombreUsuario(nombreUsuario)
                .filter(Usuario::getActivo)
                .map(UsuarioService::convertirAUsuarioAutenticado)
                .orElseThrow(() -> new UsernameNotFoundException("Usuario inexistente o desactivado"));
    }

    /** Guarda la fecha y hora del último inicio de sesión (RF-01). */
    @Transactional
    public void registrarAcceso(String nombreUsuario) {
        Usuario usuario = usuarioRepository.findByNombreUsuario(nombreUsuario)
                .orElseThrow(() -> new RecursoNoEncontradoException("El usuario no existe"));
        usuario.setUltimoAcceso(LocalDateTime.now());
    }

    /** Lista los usuarios por nombre, incluidos los desactivados (RF-04). */
    @Transactional(readOnly = true)
    public List<UsuarioDTO> listar() {
        return usuarioRepository.findAllByOrderByNombreCompletoAsc().stream()
                .map(UsuarioService::convertirADto)
                .toList();
    }

    /** Crea un usuario activo con la contraseña cifrada (RF-04, RNF-09). */
    @Transactional
    public UsuarioDTO crear(UsuarioRequest datos) {
        String nombreUsuario = datos.getNombreUsuario().strip();
        verificarNombreLibre(nombreUsuario, null);

        Usuario usuario = new Usuario();
        usuario.setNombreUsuario(nombreUsuario);
        usuario.setNombreCompleto(datos.getNombreCompleto().strip());
        usuario.setRol(buscarRol(datos.getRol()));
        usuario.setContrasenaHash(cifrar(datos.getContrasena()));
        return convertirADto(usuarioRepository.saveAndFlush(usuario));
    }

    /** Cambia el nombre o el rol de un usuario (RF-04). Si cambia el rol, cierra sus sesiones (RF-03). */
    @Transactional
    public UsuarioDTO actualizar(Integer idUsuario, ActualizacionUsuarioRequest datos) {
        Usuario usuario = buscarUsuario(idUsuario);
        String nombreUsuario = datos.getNombreUsuario().strip();
        verificarNombreLibre(nombreUsuario, idUsuario);
        verificarUltimoAdministrador(usuario, datos.getRol(), usuario.getActivo());
        boolean cambiaRol = usuario.getRol().getNombreRol() != datos.getRol();

        usuario.setNombreUsuario(nombreUsuario);
        usuario.setNombreCompleto(datos.getNombreCompleto().strip());
        usuario.setRol(buscarRol(datos.getRol()));
        usuarioRepository.saveAndFlush(usuario);
        if (cambiaRol) {
            // La sesión guarda el rol: sin cerrarla, conservaría los permisos anteriores.
            cerrarSesiones(idUsuario);
        }
        return convertirADto(usuario);
    }

    /** Cambia la contraseña y obliga a iniciar sesión con la nueva (RF-04). */
    @Transactional
    public void cambiarContrasena(Integer idUsuario, String nueva) {
        Usuario usuario = buscarUsuario(idUsuario);
        usuario.setContrasenaHash(cifrar(nueva));
        usuarioRepository.saveAndFlush(usuario);
        cerrarSesiones(idUsuario);
    }

    /** Desactiva un usuario y cierra sus sesiones; no lo borra (RF-04, RN-11; RTF-09, H09). */
    @Transactional
    public void desactivar(Integer idUsuario) {
        Usuario usuario = buscarUsuario(idUsuario);
        verificarUltimoAdministrador(usuario, usuario.getRol().getNombreRol(), false);
        usuario.setActivo(false);
        usuarioRepository.saveAndFlush(usuario);
        cerrarSesiones(idUsuario);
    }

    /** Impide quedarse sin administrador. Si dos operaciones coinciden, lo garantiza la base (A9, F15). */
    private void verificarUltimoAdministrador(Usuario usuario, NombreRol rolNuevo, boolean activoNuevo) {
        boolean esAdministradorActivo = usuario.getActivo() && usuario.esAdministrador();
        boolean seguiraSiendolo = activoNuevo && rolNuevo == NombreRol.ADMINISTRADOR;
        if (esAdministradorActivo && !seguiraSiendolo
                && usuarioRepository.countByRolNombreRolAndActivoTrue(NombreRol.ADMINISTRADOR) <= 1) {
            throw new ReglaNegocioException("Debe quedar al menos un administrador activo");
        }
    }

    private void verificarNombreLibre(String nombreUsuario, Integer idUsuario) {
        usuarioRepository.findByNombreUsuario(nombreUsuario)
                .filter(otro -> !otro.getIdUsuario().equals(idUsuario))
                .ifPresent(otro -> {
                    throw new ReglaNegocioException("Ya existe un usuario con ese nombre de usuario");
                });
    }

    private String cifrar(String contrasena) {
        // Una letra con tilde ocupa dos bytes, así que el límite de caracteres no basta.
        if (contrasena.getBytes(StandardCharsets.UTF_8).length > MAXIMO_BYTES_BCRYPT) {
            throw new ReglaNegocioException("La contraseña es demasiado larga");
        }
        return passwordEncoder.encode(contrasena);
    }

    private void cerrarSesiones(Integer idUsuario) {
        sessionRegistry.getAllPrincipals().stream()
                .filter(principal -> principal instanceof UsuarioAutenticado usuario
                        && usuario.idUsuario().equals(idUsuario))
                .flatMap(principal -> sessionRegistry.getAllSessions(principal, false).stream())
                .forEach(SessionInformation::expireNow);
    }

    private Usuario buscarUsuario(Integer idUsuario) {
        return usuarioRepository.findById(idUsuario)
                .orElseThrow(() -> new RecursoNoEncontradoException("El usuario no existe"));
    }

    private Rol buscarRol(NombreRol nombreRol) {
        return rolRepository.findByNombreRol(nombreRol)
                .orElseThrow(() -> new IllegalStateException("Falta el rol " + nombreRol + " en la base"));
    }

    private static UsuarioDTO convertirADto(Usuario usuario) {
        return new UsuarioDTO(
                usuario.getIdUsuario(),
                usuario.getNombreUsuario(),
                usuario.getNombreCompleto(),
                usuario.getRol().getNombreRol(),
                usuario.getActivo(),
                usuario.getUltimoAcceso());
    }

    private static UsuarioAutenticado convertirAUsuarioAutenticado(Usuario usuario) {
        return new UsuarioAutenticado(
                usuario.getIdUsuario(),
                usuario.getNombreUsuario(),
                usuario.getNombreCompleto(),
                usuario.getContrasenaHash(),
                usuario.getRol().getNombreRol(),
                usuario.getActivo());
    }
}
