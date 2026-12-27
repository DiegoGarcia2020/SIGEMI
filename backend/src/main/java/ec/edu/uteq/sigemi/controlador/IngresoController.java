package ec.edu.uteq.sigemi.controlador;

import ec.edu.uteq.sigemi.dto.AnulacionRequest;
import ec.edu.uteq.sigemi.dto.IngresoDTO;
import ec.edu.uteq.sigemi.dto.IngresoRequest;
import ec.edu.uteq.sigemi.servicio.InventarioService;
import ec.edu.uteq.sigemi.servicio.UsuarioAutenticado;
import jakarta.validation.Valid;
import java.time.LocalDate;
import java.util.List;
import lombok.RequiredArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.security.access.prepost.PreAuthorize;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

/** Ingresos de mercadería (IN-2 e IN-3). Solo para el administrador. */
@RestController
@RequestMapping("/api/ingresos")
@RequiredArgsConstructor
public class IngresoController {

    private final InventarioService inventarioService;

    @GetMapping
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public List<IngresoDTO> listar(
            @RequestParam("desde") LocalDate desde, @RequestParam("hasta") LocalDate hasta) {
        return inventarioService.listarIngresos(desde, hasta);
    }

    @PostMapping
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public ResponseEntity<IngresoDTO> registrar(
            @Valid @RequestBody IngresoRequest datos, @AuthenticationPrincipal UsuarioAutenticado usuario) {
        return ResponseEntity.status(HttpStatus.CREATED)
                .body(inventarioService.registrarIngreso(datos, usuario.idUsuario()));
    }

    @PostMapping("/{id}/anulacion")
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public IngresoDTO anular(@PathVariable("id") Integer idIngreso, @Valid @RequestBody AnulacionRequest datos) {
        return inventarioService.anularIngreso(idIngreso, datos.getMotivo());
    }
}
