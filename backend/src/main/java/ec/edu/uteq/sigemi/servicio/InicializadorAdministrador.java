package ec.edu.uteq.sigemi.servicio;

import ec.edu.uteq.sigemi.dto.UsuarioRequest;
import ec.edu.uteq.sigemi.modelo.NombreRol;
import ec.edu.uteq.sigemi.repositorio.UsuarioRepository;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.boot.CommandLineRunner;
import org.springframework.stereotype.Component;

/** Crea el usuario «admin» al arrancar si no hay un administrador activo (RTF-09, H02). */
@Slf4j
@Component
public class InicializadorAdministrador implements CommandLineRunner {

    private static final String NOMBRE_USUARIO = "admin";
    private static final int MINIMO_CARACTERES = 8;

    private final UsuarioRepository usuarioRepository;
    private final UsuarioService usuarioService;
    private final String contrasenaInicial;

    public InicializadorAdministrador(
            UsuarioRepository usuarioRepository,
            UsuarioService usuarioService,
            @Value("${sigemi.admin.contrasena-inicial}") String contrasenaInicial) {
        this.usuarioRepository = usuarioRepository;
        this.usuarioService = usuarioService;
        this.contrasenaInicial = contrasenaInicial;
    }

    @Override
    public void run(String... args) {
        if (usuarioRepository.existsByRolNombreRolAndActivoTrue(NombreRol.ADMINISTRADOR)) {
            return;
        }
        if (contrasenaInicial.length() < MINIMO_CARACTERES) {
            log.error("No hay un administrador activo. Defina SIGEMI_ADMIN_PASSWORD con 8 caracteres o más "
                    + "y reinicie el sistema");
            return;
        }
        usuarioService.crear(new UsuarioRequest(
                NOMBRE_USUARIO, "Administrador", NombreRol.ADMINISTRADOR, contrasenaInicial));
        log.info("Se creó el usuario {} con la contraseña inicial de la configuración", NOMBRE_USUARIO);
    }
}
