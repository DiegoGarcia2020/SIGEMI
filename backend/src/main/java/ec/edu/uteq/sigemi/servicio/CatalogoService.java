package ec.edu.uteq.sigemi.servicio;

import ec.edu.uteq.sigemi.dto.CategoriaDTO;
import ec.edu.uteq.sigemi.dto.ProductoDTO;
import ec.edu.uteq.sigemi.dto.ProductoDetalleDTO;
import ec.edu.uteq.sigemi.dto.ProductoRequest;
import ec.edu.uteq.sigemi.modelo.Categoria;
import ec.edu.uteq.sigemi.modelo.Producto;
import ec.edu.uteq.sigemi.repositorio.CategoriaRepository;
import ec.edu.uteq.sigemi.repositorio.ProductoRepository;
import java.math.BigDecimal;
import java.util.List;
import java.util.stream.Stream;
import lombok.RequiredArgsConstructor;
import org.springframework.data.domain.Sort;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

/** Búsqueda de productos en caja (VC-2) y administración del catálogo (AR-3). */
@Service
@RequiredArgsConstructor
public class CatalogoService {

    private static final int STOCK_MINIMO_POR_DEFECTO = 5;
    private static final String PRODUCTO_INEXISTENTE = "El producto no existe";

    private final CategoriaRepository categoriaRepository;
    private final ProductoRepository productoRepository;

    /** Busca un producto activo por su código exacto (RF-07). */
    @Transactional(readOnly = true)
    public ProductoDTO buscarPorCodigo(String codigoBarras) {
        return productoRepository.findByCodigoBarrasAndActivoTrue(codigoBarras.strip())
                .map(CatalogoService::convertirADto)
                .orElseThrow(() -> new RecursoNoEncontradoException("No hay un producto activo con ese código"));
    }

    /** Busca hasta 20 productos activos por una parte del nombre o por el código (RF-07). */
    @Transactional(readOnly = true)
    public List<ProductoDTO> buscarPorNombre(String texto) {
        if (texto.isBlank()) {
            return List.of();
        }
        return productoRepository.buscar(escaparComodines(texto.strip())).stream()
                .map(CatalogoService::convertirADto)
                .toList();
    }

    /** Lista las categorías activas (RF-05). */
    @Transactional(readOnly = true)
    public List<CategoriaDTO> listarCategorias() {
        return categoriaRepository.findByActivoTrueOrderByNombreCategoriaAsc().stream()
                .map(CatalogoService::convertirADto)
                .toList();
    }

    /** Lista todas las categorías, también las desactivadas, para poder reactivarlas (RF-05). */
    @Transactional(readOnly = true)
    public List<CategoriaDTO> listarTodasLasCategorias() {
        return categoriaRepository.findAll(Sort.by("nombreCategoria")).stream()
                .map(CatalogoService::convertirADto)
                .toList();
    }

    /** Crea una categoría si el id es nulo; si no, la actualiza (RF-05). */
    @Transactional
    public CategoriaDTO guardarCategoria(Integer idCategoria, CategoriaDTO datos) {
        Categoria categoria = idCategoria == null ? new Categoria() : buscarCategoria(idCategoria);
        String nombre = datos.getNombreCategoria().strip();
        boolean cambiaElNombre = !nombre.equalsIgnoreCase(categoria.getNombreCategoria());
        if (cambiaElNombre && categoriaRepository.existsByNombreCategoriaIgnoreCase(nombre)) {
            throw new ReglaNegocioException("Ya existe una categoría con ese nombre");
        }

        categoria.setNombreCategoria(nombre);
        if (datos.getActivo() != null) {
            categoria.setActivo(datos.getActivo());
        }
        return convertirADto(categoriaRepository.saveAndFlush(categoria));
    }

    /** Desactiva una categoría; sus productos se conservan (RF-05, RN-11). */
    @Transactional
    public void desactivarCategoria(Integer idCategoria) {
        buscarCategoria(idCategoria).setActivo(false);
    }

    /** Lista todos los productos con su costo, incluidos los desactivados (RF-06). */
    @Transactional(readOnly = true)
    public List<ProductoDetalleDTO> listarProductos() {
        return productoRepository.findAll(Sort.by("nombreProducto")).stream()
                .map(CatalogoService::convertirADetalle)
                .toList();
    }

    /** Datos completos de un producto para editarlo (RF-06). */
    @Transactional(readOnly = true)
    public ProductoDetalleDTO obtenerProducto(Integer idProducto) {
        return productoRepository.findById(idProducto)
                .map(CatalogoService::convertirADetalle)
                .orElseThrow(() -> new RecursoNoEncontradoException(PRODUCTO_INEXISTENTE));
    }

    /** Crea un producto si el id es nulo; si no, lo actualiza sin tocar su stock (RF-06). */
    @Transactional
    public ProductoDetalleDTO guardarProducto(Integer idProducto, ProductoRequest datos) {
        // Se bloquean juntos y en orden de id, para no cruzarse con una venta o la apertura de un paquete.
        List<Producto> bloqueados = productoRepository.bloquearParaActualizar(
                Stream.of(idProducto, datos.getIdProductoPaquete()).filter(id -> id != null).distinct().toList());
        Producto producto = idProducto == null
                ? new Producto()
                : elegir(bloqueados, idProducto, PRODUCTO_INEXISTENTE);

        asignarCategoria(producto, datos.getIdCategoria());
        asignarPaquete(producto, datos, bloqueados);
        producto.setCodigoBarras(datos.getCodigoBarras().strip());
        producto.setNombreProducto(datos.getNombreProducto().strip());
        producto.setCosto(datos.getCosto());
        producto.setPrecioVenta(datos.getPrecioVenta());
        producto.setStockMinimo(datos.getStockMinimo() == null ? STOCK_MINIMO_POR_DEFECTO : datos.getStockMinimo());
        return convertirADetalle(productoRepository.saveAndFlush(producto));
    }

    /** Cambia el precio de venta; las ventas anteriores conservan el suyo (RF-08). */
    @Transactional
    public ProductoDetalleDTO cambiarPrecio(Integer idProducto, BigDecimal precioVenta) {
        Producto producto = bloquearProducto(idProducto);
        producto.setPrecioVenta(precioVenta);
        return convertirADetalle(producto);
    }

    /** Desactiva un producto: deja de venderse, pero conserva su historial (RF-06, RN-11). */
    @Transactional
    public void desactivarProducto(Integer idProducto) {
        bloquearProducto(idProducto).setActivo(false);
    }

    /** Vuelve a activar un producto con el código, el precio y el stock que tenía (RF-06). */
    @Transactional
    public ProductoDetalleDTO reactivarProducto(Integer idProducto) {
        Producto producto = bloquearProducto(idProducto);
        producto.setActivo(true);
        return convertirADetalle(producto);
    }

    private void asignarCategoria(Producto producto, Integer idCategoria) {
        Categoria actual = producto.getCategoria();
        if (actual != null && actual.getIdCategoria().equals(idCategoria)) {
            return;
        }
        Categoria nueva = buscarCategoria(idCategoria);
        if (!nueva.getActivo()) {
            throw new ReglaNegocioException("La categoría elegida está desactivada");
        }
        producto.setCategoria(nueva);
    }

    /** Un producto suelto necesita su paquete y más de una unidad por paquete (RN-04). */
    private static void asignarPaquete(Producto producto, ProductoRequest datos, List<Producto> bloqueados) {
        Integer idPaquete = datos.getIdProductoPaquete();
        Integer unidades = datos.getUnidadesPorPaquete();
        if (idPaquete == null && unidades == null) {
            producto.setProductoPaquete(null);
            producto.setUnidadesPorPaquete(null);
            return;
        }
        if (idPaquete == null || unidades == null || unidades <= 1) {
            throw new ReglaNegocioException(
                    "Un producto suelto necesita su paquete y más de una unidad por paquete");
        }
        if (idPaquete.equals(producto.getIdProducto())) {
            throw new ReglaNegocioException("Un producto no puede ser su propio paquete");
        }
        Producto paquete = elegir(bloqueados, idPaquete, "El paquete elegido no existe");
        if (paquete.esSuelto()) {
            throw new ReglaNegocioException("El paquete elegido es un producto suelto");
        }
        producto.setProductoPaquete(paquete);
        producto.setUnidadesPorPaquete(unidades);
    }

    private Producto bloquearProducto(Integer idProducto) {
        return elegir(productoRepository.bloquearParaActualizar(List.of(idProducto)),
                idProducto, PRODUCTO_INEXISTENTE);
    }

    private static Producto elegir(List<Producto> productos, Integer idProducto, String mensaje) {
        return productos.stream()
                .filter(producto -> producto.getIdProducto().equals(idProducto))
                .findFirst()
                .orElseThrow(() -> new RecursoNoEncontradoException(mensaje));
    }

    private Categoria buscarCategoria(Integer idCategoria) {
        return categoriaRepository.findById(idCategoria)
                .orElseThrow(() -> new RecursoNoEncontradoException("La categoría no existe"));
    }

    /** Hace que %, _ y \ se busquen como texto y no como comodines de ILIKE. */
    private static String escaparComodines(String texto) {
        return texto.replace("\\", "\\\\").replace("%", "\\%").replace("_", "\\_");
    }

    private static CategoriaDTO convertirADto(Categoria categoria) {
        return new CategoriaDTO(categoria.getIdCategoria(), categoria.getNombreCategoria(), categoria.getActivo());
    }

    private static ProductoDTO convertirADto(Producto producto) {
        Producto paquete = producto.getProductoPaquete();
        return new ProductoDTO(
                producto.getIdProducto(),
                producto.getCodigoBarras(),
                producto.getNombreProducto(),
                producto.getCategoria().getNombreCategoria(),
                producto.getPrecioVenta(),
                producto.getStock(),
                producto.tieneStockBajo(),
                paquete == null ? null : paquete.getIdProducto(),
                producto.getUnidadesPorPaquete(),
                paquete == null ? null : paquete.getStock());
    }

    private static ProductoDetalleDTO convertirADetalle(Producto producto) {
        return new ProductoDetalleDTO(
                producto.getIdProducto(),
                producto.getCodigoBarras(),
                producto.getNombreProducto(),
                producto.getCategoria().getIdCategoria(),
                producto.getCategoria().getNombreCategoria(),
                producto.getCosto(),
                producto.getPrecioVenta(),
                producto.getStock(),
                producto.getStockMinimo(),
                producto.esSuelto() ? producto.getProductoPaquete().getIdProducto() : null,
                producto.getUnidadesPorPaquete(),
                producto.getActivo());
    }
}
