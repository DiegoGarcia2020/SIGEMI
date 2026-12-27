package ec.edu.uteq.sigemi.controlador;

import ec.edu.uteq.sigemi.dto.ActualizacionUsuarioRequest;
import ec.edu.uteq.sigemi.dto.ContrasenaRequest;
import ec.edu.uteq.sigemi.dto.UsuarioDTO;
import ec.edu.uteq.sigemi.dto.UsuarioRequest;
import ec.edu.uteq.sigemi.servicio.UsuarioService;
import jakarta.validation.Valid;
import java.util.List;
import lombok.RequiredArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.security.access.prepost.PreAuthorize;
import org.springframework.web.bind.annotation.DeleteMapping;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/** Gestión de usuarios (AR-2). Solo para el administrador. */
@RestController
@RequestMapping("/api/usuarios")
@PreAuthorize("hasRole('ADMINISTRADOR')")
@RequiredArgsConstructor
public class UsuarioController {

    private final UsuarioService usuarioService;

    @GetMapping
    public List<UsuarioDTO> listar() {
        return usuarioService.listar();
    }

    @PostMapping
    public ResponseEntity<UsuarioDTO> crear(@Valid @RequestBody UsuarioRequest datos) {
        return ResponseEntity.status(HttpStatus.CREATED).body(usuarioService.crear(datos));
    }

    @PutMapping("/{id}")
    public UsuarioDTO actualizar(
            @PathVariable("id") Integer idUsuario, @Valid @RequestBody ActualizacionUsuarioRequest datos) {
        return usuarioService.actualizar(idUsuario, datos);
    }

    @PutMapping("/{id}/contrasena")
    public ResponseEntity<Void> cambiarContrasena(
            @PathVariable("id") Integer idUsuario, @Valid @RequestBody ContrasenaRequest datos) {
        usuarioService.cambiarContrasena(idUsuario, datos.getContrasenaNueva());
        return ResponseEntity.noContent().build();
    }

    /** Desactiva el usuario; nunca lo borra (RN-11). */
    @DeleteMapping("/{id}")
    public ResponseEntity<Void> desactivar(@PathVariable("id") Integer idUsuario) {
        usuarioService.desactivar(idUsuario);
        return ResponseEntity.noContent().build();
    }
}
