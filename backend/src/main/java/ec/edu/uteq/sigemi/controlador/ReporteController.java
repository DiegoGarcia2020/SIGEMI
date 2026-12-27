package ec.edu.uteq.sigemi.controlador;

import ec.edu.uteq.sigemi.dto.ReporteInventarioDTO;
import ec.edu.uteq.sigemi.servicio.ReporteService;
import java.time.LocalDate;
import lombok.RequiredArgsConstructor;
import org.springframework.http.HttpHeaders;
import org.springframework.http.MediaType;
import org.springframework.http.ResponseEntity;
import org.springframework.security.access.prepost.PreAuthorize;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

/** Reportes (AR-5). Solo para el administrador. */
@RestController
@RequestMapping("/api/reportes")
@PreAuthorize("hasRole('ADMINISTRADOR')")
@RequiredArgsConstructor
public class ReporteController {

    private final ReporteService reporteService;

    @GetMapping("/ventas")
    public ResponseEntity<byte[]> ventas(
            @RequestParam("desde") LocalDate desde, @RequestParam("hasta") LocalDate hasta) {
        return responderPdf("ventas", reporteService.reporteVentas(desde, hasta));
    }

    @GetMapping("/mas-vendidos")
    public ResponseEntity<byte[]> masVendidos(
            @RequestParam("desde") LocalDate desde, @RequestParam("hasta") LocalDate hasta) {
        return responderPdf("mas-vendidos", reporteService.reporteMasVendidos(desde, hasta));
    }

    /** Datos del inventario para verlos en pantalla. */
    @GetMapping("/inventario")
    public ReporteInventarioDTO inventario() {
        return reporteService.obtenerInventario();
    }

    @GetMapping("/inventario/pdf")
    public ResponseEntity<byte[]> inventarioPdf() {
        return responderPdf("inventario", reporteService.reporteInventario());
    }

    @GetMapping("/bajas")
    public ResponseEntity<byte[]> bajas(
            @RequestParam("desde") LocalDate desde, @RequestParam("hasta") LocalDate hasta) {
        return responderPdf("bajas", reporteService.reporteBajas(desde, hasta));
    }

    private static ResponseEntity<byte[]> responderPdf(String nombre, byte[] pdf) {
        return ResponseEntity.ok()
                .contentType(MediaType.APPLICATION_PDF)
                .header(HttpHeaders.CONTENT_DISPOSITION, "inline; filename=\"" + nombre + ".pdf\"")
                .body(pdf);
    }
}
