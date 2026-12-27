package ec.edu.uteq.sigemi.controlador;

import ec.edu.uteq.sigemi.dto.PanelDTO;
import ec.edu.uteq.sigemi.servicio.ReporteService;
import java.time.LocalDate;
import lombok.RequiredArgsConstructor;
import org.springframework.security.access.prepost.PreAuthorize;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

/** Panel del día (AR-4). Solo para el administrador. */
@RestController
@RequestMapping("/api/panel")
@RequiredArgsConstructor
public class PanelController {

    private final ReporteService reporteService;

    /** Sin fecha, muestra el día de hoy. */
    @GetMapping
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public PanelDTO obtenerPanel(@RequestParam(value = "fecha", required = false) LocalDate fecha) {
        return reporteService.obtenerPanelDelDia(fecha == null ? LocalDate.now() : fecha);
    }
}
