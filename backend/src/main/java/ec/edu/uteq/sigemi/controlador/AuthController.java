package ec.edu.uteq.sigemi.controlador;

import ec.edu.uteq.sigemi.dto.LoginRequest;
import ec.edu.uteq.sigemi.dto.SesionDTO;
import ec.edu.uteq.sigemi.servicio.UsuarioAutenticado;
import ec.edu.uteq.sigemi.servicio.UsuarioService;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import jakarta.validation.Valid;
import lombok.RequiredArgsConstructor;
import org.springframework.http.ResponseEntity;
import org.springframework.security.authentication.AuthenticationManager;
import org.springframework.security.authentication.UsernamePasswordAuthenticationToken;
import org.springframework.security.core.Authentication;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.security.core.context.SecurityContext;
import org.springframework.security.core.context.SecurityContextHolder;
import org.springframework.security.web.authentication.logout.SecurityContextLogoutHandler;
import org.springframework.security.web.authentication.session.SessionAuthenticationStrategy;
import org.springframework.security.web.context.SecurityContextRepository;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/** Inicio, consulta y cierre de la sesión (AR-1). */
@RestController
@RequestMapping("/api/auth")
@RequiredArgsConstructor
public class AuthController {

    private final UsuarioService usuarioService;
    private final AuthenticationManager authenticationManager;
    private final SessionAuthenticationStrategy sessionAuthenticationStrategy;
    private final SecurityContextRepository securityContextRepository;

    @PostMapping("/login")
    public ResponseEntity<SesionDTO> iniciarSesion(
            @Valid @RequestBody LoginRequest datos, HttpServletRequest request, HttpServletResponse response) {
        Authentication autenticacion = authenticationManager.authenticate(
                UsernamePasswordAuthenticationToken.unauthenticated(datos.getNombreUsuario(), datos.getContrasena()));

        // Como el inicio de sesión es manual, aquí se cambia el id de la sesión y se registra (A10, Seguridad).
        sessionAuthenticationStrategy.onAuthentication(autenticacion, request, response);
        SecurityContext contexto = SecurityContextHolder.createEmptyContext();
        contexto.setAuthentication(autenticacion);
        SecurityContextHolder.setContext(contexto);
        securityContextRepository.saveContext(contexto, request, response);

        UsuarioAutenticado usuario = (UsuarioAutenticado) autenticacion.getPrincipal();
        usuarioService.registrarAcceso(usuario.nombreUsuario());
        return ResponseEntity.ok(convertirADto(usuario));
    }

    /** Es público: la primera respuesta entrega la cookie XSRF-TOKEN que necesita el inicio de sesión (A11, C9). */
    @GetMapping("/sesion")
    public ResponseEntity<SesionDTO> consultarSesion(@AuthenticationPrincipal UsuarioAutenticado usuario) {
        if (usuario == null) {
            return ResponseEntity.noContent().build();
        }
        return ResponseEntity.ok(convertirADto(usuario));
    }

    @PostMapping("/logout")
    public ResponseEntity<Void> cerrarSesion(
            Authentication autenticacion, HttpServletRequest request, HttpServletResponse response) {
        new SecurityContextLogoutHandler().logout(request, response, autenticacion);
        return ResponseEntity.noContent().build();
    }

    private static SesionDTO convertirADto(UsuarioAutenticado usuario) {
        return new SesionDTO(usuario.idUsuario(), usuario.nombreCompleto(), usuario.rol());
    }
}
