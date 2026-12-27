package ec.edu.uteq.sigemi.controlador;

import ec.edu.uteq.sigemi.dto.AnulacionRequest;
import ec.edu.uteq.sigemi.dto.TicketDTO;
import ec.edu.uteq.sigemi.dto.VentaDTO;
import ec.edu.uteq.sigemi.dto.VentaRequest;
import ec.edu.uteq.sigemi.servicio.UsuarioAutenticado;
import ec.edu.uteq.sigemi.servicio.VentaService;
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
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

/** Ventas (VC-3 a VC-6). */
@RestController
@RequestMapping("/api/ventas")
@RequiredArgsConstructor
public class VentaController {

    private final VentaService ventaService;

    @PostMapping
    @PreAuthorize("hasAnyRole('ADMINISTRADOR', 'CAJERO')")
    public ResponseEntity<VentaDTO> confirmar(
            @Valid @RequestBody VentaRequest datos, @AuthenticationPrincipal UsuarioAutenticado usuario) {
        return ResponseEntity.status(HttpStatus.CREATED)
                .body(ventaService.confirmarVenta(datos, usuario.idUsuario()));
    }

    @GetMapping("/{id}/ticket")
    @PreAuthorize("hasAnyRole('ADMINISTRADOR', 'CAJERO')")
    public TicketDTO obtenerTicket(@PathVariable("id") Integer idVenta) {
        return ventaService.obtenerTicket(idVenta);
    }

    @PostMapping("/{id}/anulacion")
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public VentaDTO anular(
            @PathVariable("id") Integer idVenta,
            @Valid @RequestBody AnulacionRequest datos,
            @AuthenticationPrincipal UsuarioAutenticado usuario) {
        return ventaService.anularVenta(idVenta, datos.getMotivo(), usuario.idUsuario());
    }

    @GetMapping
    @PreAuthorize("hasAnyRole('ADMINISTRADOR', 'CAJERO')")
    public List<VentaDTO> listarDeCaja(@RequestParam("caja") Integer idCaja) {
        return ventaService.listarVentasDeCaja(idCaja);
    }
}
