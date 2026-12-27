package ec.edu.uteq.sigemi.controlador;

import ec.edu.uteq.sigemi.dto.ProveedorDTO;
import ec.edu.uteq.sigemi.servicio.InventarioService;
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
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;

/** Proveedores (IN-1). Solo para el administrador. */
@RestController
@RequestMapping("/api/proveedores")
@RequiredArgsConstructor
public class ProveedorController {

    private final InventarioService inventarioService;

    @GetMapping
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public List<ProveedorDTO> listar() {
        return inventarioService.listarProveedores();
    }

    @PostMapping
    @ResponseStatus(HttpStatus.CREATED)
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public ProveedorDTO guardar(@Valid @RequestBody ProveedorDTO datos) {
        return inventarioService.guardarProveedor(null, datos);
    }

    @PutMapping("/{id}")
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public ProveedorDTO guardar(@PathVariable("id") Integer idProveedor, @Valid @RequestBody ProveedorDTO datos) {
        return inventarioService.guardarProveedor(idProveedor, datos);
    }

    /** Desactiva el proveedor; nunca lo borra (RN-11). */
    @DeleteMapping("/{id}")
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public ResponseEntity<Void> desactivar(@PathVariable("id") Integer idProveedor) {
        inventarioService.desactivarProveedor(idProveedor);
        return ResponseEntity.noContent().build();
    }
}
