package ec.edu.uteq.sigemi.controlador;

import ec.edu.uteq.sigemi.dto.AperturaPaqueteRequest;
import ec.edu.uteq.sigemi.dto.MovimientoDTO;
import ec.edu.uteq.sigemi.dto.MovimientoRequest;
import ec.edu.uteq.sigemi.dto.StockBajoDTO;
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
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/** Bajas, apertura de paquetes y alerta de stock bajo (IN-4, IN-5 e IN-7). */
@RestController
@RequestMapping("/api/movimientos")
@RequiredArgsConstructor
public class MovimientoController {

    private final InventarioService inventarioService;

    @PostMapping
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public ResponseEntity<MovimientoDTO> registrar(
            @Valid @RequestBody MovimientoRequest datos, @AuthenticationPrincipal UsuarioAutenticado usuario) {
        return ResponseEntity.status(HttpStatus.CREATED)
                .body(inventarioService.registrarMovimiento(datos, usuario.idUsuario()));
    }

    /** También la usa el cajero, cuando vende una unidad suelta y no quedan abiertas. */
    @PostMapping("/apertura-paquete")
    @PreAuthorize("hasAnyRole('ADMINISTRADOR', 'CAJERO')")
    public List<MovimientoDTO> abrirPaquete(
            @Valid @RequestBody AperturaPaqueteRequest datos, @AuthenticationPrincipal UsuarioAutenticado usuario) {
        return inventarioService.abrirPaquete(datos, usuario.idUsuario());
    }

    @GetMapping("/stock-bajo")
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public List<StockBajoDTO> listarStockBajo() {
        return inventarioService.listarStockBajo();
    }
}
