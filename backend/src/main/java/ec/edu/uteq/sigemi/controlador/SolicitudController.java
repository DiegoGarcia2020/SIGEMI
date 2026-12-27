package ec.edu.uteq.sigemi.controlador;

import ec.edu.uteq.sigemi.dto.SolicitudDTO;
import ec.edu.uteq.sigemi.dto.SolicitudRequest;
import ec.edu.uteq.sigemi.servicio.InventarioService;
import ec.edu.uteq.sigemi.servicio.UsuarioAutenticado;
import jakarta.validation.Valid;
import java.util.List;
import lombok.RequiredArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.security.access.prepost.PreAuthorize;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/** Productos que piden los clientes y no hay (IN-6). */
@RestController
@RequestMapping("/api/solicitudes")
@RequiredArgsConstructor
public class SolicitudController {

    private final InventarioService inventarioService;

    @PostMapping
    @PreAuthorize("hasAnyRole('ADMINISTRADOR', 'CAJERO')")
    public ResponseEntity<SolicitudDTO> anotar(
            @Valid @RequestBody SolicitudRequest datos, @AuthenticationPrincipal UsuarioAutenticado usuario) {
        return ResponseEntity.status(HttpStatus.CREATED)
                .body(inventarioService.anotarSolicitud(datos, usuario.idUsuario()));
    }

    @GetMapping
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public List<SolicitudDTO> listarPendientes() {
        return inventarioService.listarSolicitudesPendientes();
    }

    @PutMapping("/{id}/atendida")
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public ResponseEntity<Void> atender(@PathVariable("id") Integer idSolicitud) {
        inventarioService.atenderSolicitud(idSolicitud);
        return ResponseEntity.noContent().build();
    }
}
