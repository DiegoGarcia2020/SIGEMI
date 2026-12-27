package ec.edu.uteq.sigemi.controlador;

import ec.edu.uteq.sigemi.dto.RespaldoDTO;
import ec.edu.uteq.sigemi.servicio.RespaldoService;
import java.util.List;
import lombok.RequiredArgsConstructor;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.security.access.prepost.PreAuthorize;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/** Respaldos (AR-6 y AR-7). Solo para el administrador. */
@RestController
@RequestMapping("/api/respaldos")
@PreAuthorize("hasRole('ADMINISTRADOR')")
@RequiredArgsConstructor
public class RespaldoController {

    private final RespaldoService respaldoService;

    @PostMapping
    public ResponseEntity<RespaldoDTO> generar() {
        return ResponseEntity.status(HttpStatus.CREATED).body(respaldoService.generarRespaldo());
    }

    @GetMapping
    public List<RespaldoDTO> listar() {
        return respaldoService.listarRespaldos();
    }

    /** Reemplaza todos los datos. La pantalla pide dos confirmaciones antes de llamarla (RF-29). */
    @PostMapping("/{nombre}/restauracion")
    public ResponseEntity<Void> restaurar(@PathVariable("nombre") String nombreArchivo) {
        respaldoService.restaurarRespaldo(nombreArchivo);
        return ResponseEntity.noContent().build();
    }
}
