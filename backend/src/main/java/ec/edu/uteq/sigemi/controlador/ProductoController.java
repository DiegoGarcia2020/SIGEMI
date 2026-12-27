package ec.edu.uteq.sigemi.controlador;

import ec.edu.uteq.sigemi.dto.PrecioRequest;
import ec.edu.uteq.sigemi.dto.ProductoDTO;
import ec.edu.uteq.sigemi.dto.ProductoDetalleDTO;
import ec.edu.uteq.sigemi.dto.ProductoRequest;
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
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;

/** Búsqueda en caja (VC-2) y administración de productos (AR-3). */
@RestController
@RequestMapping("/api/productos")
@RequiredArgsConstructor
public class ProductoController {

    private final CatalogoService catalogoService;

    @GetMapping("/codigo/{codigo}")
    @PreAuthorize("hasAnyRole('ADMINISTRADOR', 'CAJERO')")
    public ProductoDTO buscarPorCodigo(@PathVariable("codigo") String codigoBarras) {
        return catalogoService.buscarPorCodigo(codigoBarras);
    }

    @GetMapping(params = "texto")
    @PreAuthorize("hasAnyRole('ADMINISTRADOR', 'CAJERO')")
    public List<ProductoDTO> buscarPorNombre(@RequestParam("texto") String texto) {
        return catalogoService.buscarPorNombre(texto);
    }

    /** Lista completa con el costo; la caja usa la búsqueda por texto, que no lo incluye. */
    @GetMapping
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public List<ProductoDetalleDTO> listar() {
        return catalogoService.listarProductos();
    }

    @GetMapping("/{id}")
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public ProductoDetalleDTO obtener(@PathVariable("id") Integer idProducto) {
        return catalogoService.obtenerProducto(idProducto);
    }

    @PostMapping
    @ResponseStatus(HttpStatus.CREATED)
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public ProductoDetalleDTO guardar(@Valid @RequestBody ProductoRequest datos) {
        return catalogoService.guardarProducto(null, datos);
    }

    @PutMapping("/{id}")
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public ProductoDetalleDTO guardar(
            @PathVariable("id") Integer idProducto, @Valid @RequestBody ProductoRequest datos) {
        return catalogoService.guardarProducto(idProducto, datos);
    }

    @PutMapping("/{id}/precio")
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public ProductoDetalleDTO cambiarPrecio(
            @PathVariable("id") Integer idProducto, @Valid @RequestBody PrecioRequest datos) {
        return catalogoService.cambiarPrecio(idProducto, datos.getPrecioVenta());
    }

    /** Deshace una desactivación. */
    @PutMapping("/{id}/activacion")
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public ProductoDetalleDTO reactivar(@PathVariable("id") Integer idProducto) {
        return catalogoService.reactivarProducto(idProducto);
    }

    /** Desactiva el producto; nunca lo borra (RN-11). */
    @DeleteMapping("/{id}")
    @PreAuthorize("hasRole('ADMINISTRADOR')")
    public ResponseEntity<Void> desactivar(@PathVariable("id") Integer idProducto) {
        catalogoService.desactivarProducto(idProducto);
        return ResponseEntity.noContent().build();
    }
}
