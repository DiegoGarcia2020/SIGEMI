package ec.edu.uteq.sigemi.controlador;

import ec.edu.uteq.sigemi.dto.CategoriaDTO;
import ec.edu.uteq.sigemi.servicio.CatalogoService;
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

/** Categorías de productos (AR-3). */
@RestController
@RequestMapping("/api/categorias")
@RequiredArgsConstructor
public class CategoriaController {

    private final CatalogoService catalogoService;

    @GetMapping
    @PreAuthorize("hasAnyRole('ADMINISTRADOR', 'CAJERO')")
    public List<CategoriaDTO> listar() {
        return catalogoService.listarCategorias();
    }

    /** También trae las desactivadas; para reactivar una se guarda con activo = true. */
    @GetMapping(params = "incluirDesactivadas=true")
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public List<CategoriaDTO> listarTodas() {
        return catalogoService.listarTodasLasCategorias();
    }

    @PostMapping
    @ResponseStatus(HttpStatus.CREATED)
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public CategoriaDTO guardar(@Valid @RequestBody CategoriaDTO datos) {
        return catalogoService.guardarCategoria(null, datos);
    }

    @PutMapping("/{id}")
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public CategoriaDTO guardar(@PathVariable("id") Integer idCategoria, @Valid @RequestBody CategoriaDTO datos) {
        return catalogoService.guardarCategoria(idCategoria, datos);
    }

    /** Desactiva la categoría; nunca la borra (RN-11). */
    @DeleteMapping("/{id}")
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public ResponseEntity<Void> desactivar(@PathVariable("id") Integer idCategoria) {
        catalogoService.desactivarCategoria(idCategoria);
        return ResponseEntity.noContent().build();
    }
}
