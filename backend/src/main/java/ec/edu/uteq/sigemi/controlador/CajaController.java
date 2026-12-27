package ec.edu.uteq.sigemi.controlador;

import ec.edu.uteq.sigemi.dto.AperturaCajaRequest;
import ec.edu.uteq.sigemi.dto.CajaDTO;
import ec.edu.uteq.sigemi.dto.CierreCajaDTO;
import ec.edu.uteq.sigemi.dto.CierreCajaRequest;
import ec.edu.uteq.sigemi.servicio.CajaService;
import ec.edu.uteq.sigemi.servicio.UsuarioAutenticado;
import jakarta.validation.Valid;
import lombok.RequiredArgsConstructor;
import org.springframework.http.HttpHeaders;
import org.springframework.http.HttpStatus;
import org.springframework.http.MediaType;
import org.springframework.http.ResponseEntity;
import org.springframework.security.access.prepost.PreAuthorize;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/** Apertura, consulta y cierre de la caja (VC-1 y VC-7). */
@RestController
@RequestMapping("/api/caja")
@RequiredArgsConstructor
public class CajaController {

    private final CajaService cajaService;

    @PostMapping("/apertura")
    @PreAuthorize("hasAnyRole('ADMINISTRADOR', 'CAJERO')")
    public ResponseEntity<CajaDTO> abrir(
            @Valid @RequestBody AperturaCajaRequest datos, @AuthenticationPrincipal UsuarioAutenticado usuario) {
        return ResponseEntity.status(HttpStatus.CREATED)
                .body(cajaService.abrirCaja(datos.getMontoInicial(), usuario.idUsuario()));
    }

    /** Responde 204 si no hay una caja abierta: es una situación normal, no un error. */
    @GetMapping("/abierta")
    @PreAuthorize("hasAnyRole('ADMINISTRADOR', 'CAJERO')")
    public ResponseEntity<CajaDTO> consultarAbierta() {
        return cajaService.consultarCajaAbierta()
                .map(ResponseEntity::ok)
                .orElseGet(() -> ResponseEntity.noContent().build());
    }

    @PostMapping("/cierre")
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public CierreCajaDTO cerrar(
            @Valid @RequestBody CierreCajaRequest datos, @AuthenticationPrincipal UsuarioAutenticado usuario) {
        return cajaService.cerrarCaja(datos.getEfectivoContado(), usuario.idUsuario());
    }

    @GetMapping("/{id}/comprobante")
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public ResponseEntity<byte[]> descargarComprobante(@PathVariable("id") Integer idCaja) {
        return ResponseEntity.ok()
                .contentType(MediaType.APPLICATION_PDF)
                .header(HttpHeaders.CONTENT_DISPOSITION, "inline; filename=\"cierre-caja-" + idCaja + ".pdf\"")
                .body(cajaService.generarComprobanteCierre(idCaja));
    }
}
