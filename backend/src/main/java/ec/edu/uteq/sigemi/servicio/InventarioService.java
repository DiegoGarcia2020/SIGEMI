package ec.edu.uteq.sigemi.servicio;

import ec.edu.uteq.sigemi.dto.AperturaPaqueteRequest;
import ec.edu.uteq.sigemi.dto.IngresoDTO;
import ec.edu.uteq.sigemi.dto.IngresoRequest;
import ec.edu.uteq.sigemi.dto.LineaIngresoRequest;
import ec.edu.uteq.sigemi.dto.MovimientoDTO;
import ec.edu.uteq.sigemi.dto.MovimientoRequest;
import ec.edu.uteq.sigemi.dto.ProveedorDTO;
import ec.edu.uteq.sigemi.dto.SolicitudDTO;
import ec.edu.uteq.sigemi.dto.SolicitudRequest;
import ec.edu.uteq.sigemi.dto.StockBajoDTO;
import ec.edu.uteq.sigemi.modelo.DetalleIngreso;
import ec.edu.uteq.sigemi.modelo.EstadoIngreso;
import ec.edu.uteq.sigemi.modelo.EstadoSolicitud;
import ec.edu.uteq.sigemi.modelo.Ingreso;
import ec.edu.uteq.sigemi.modelo.MovimientoInventario;
import ec.edu.uteq.sigemi.modelo.Producto;
import ec.edu.uteq.sigemi.modelo.ProductoSolicitado;
import ec.edu.uteq.sigemi.modelo.Proveedor;
import ec.edu.uteq.sigemi.modelo.TipoMovimiento;
import ec.edu.uteq.sigemi.modelo.Usuario;
import ec.edu.uteq.sigemi.repositorio.IngresoRepository;
import ec.edu.uteq.sigemi.repositorio.MovimientoRepository;
import ec.edu.uteq.sigemi.repositorio.ProductoRepository;
import ec.edu.uteq.sigemi.repositorio.ProveedorRepository;
import ec.edu.uteq.sigemi.repositorio.SolicitudRepository;
import ec.edu.uteq.sigemi.repositorio.UsuarioRepository;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Map;
import java.util.function.Function;
import java.util.stream.Collectors;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

/** Proveedores, ingresos, movimientos de stock y productos solicitados (IN-1 a IN-7). */
@Service
@RequiredArgsConstructor
public class InventarioService {

    private static final String PRODUCTO_INEXISTENTE = "El producto no existe";

    private final ProveedorRepository proveedorRepository;
    private final IngresoRepository ingresoRepository;
    private final ProductoRepository productoRepository;
    private final MovimientoRepository movimientoRepository;
    private final SolicitudRepository solicitudRepository;
    private final UsuarioRepository usuarioRepository;

    /** Lista los proveedores activos (RF-09). */
    @Transactional(readOnly = true)
    public List<ProveedorDTO> listarProveedores() {
        return proveedorRepository.findByActivoTrueOrderByNombreProveedorAsc().stream()
                .map(InventarioService::convertirADto)
                .toList();
    }

    /** Crea un proveedor si el id es nulo; si no, lo actualiza (RF-09). */
    @Transactional
    public ProveedorDTO guardarProveedor(Integer idProveedor, ProveedorDTO datos) {
        Proveedor proveedor = idProveedor == null ? new Proveedor() : buscarProveedor(idProveedor);
        proveedor.setNombreProveedor(datos.getNombreProveedor().strip());
        proveedor.setTelefono(vacioANulo(datos.getTelefono()));
        proveedor.setRuc(vacioANulo(datos.getRuc()));
        if (datos.getActivo() != null) {
            proveedor.setActivo(datos.getActivo());
        }
        return convertirADto(proveedorRepository.save(proveedor));
    }

    /** Desactiva un proveedor; sus ingresos se conservan (RF-09, RN-11). */
    @Transactional
    public void desactivarProveedor(Integer idProveedor) {
        buscarProveedor(idProveedor).setActivo(false);
    }

    /** Lista los ingresos de un período, con los dos días incluidos, del más reciente al más antiguo (RF-11). */
    @Transactional(readOnly = true)
    public List<IngresoDTO> listarIngresos(LocalDate desde, LocalDate hasta) {
        if (desde.isAfter(hasta)) {
            throw new DatosNoValidosException("La fecha inicial no puede ser posterior a la final");
        }
        return ingresoRepository.listarPorPeriodo(desde.atStartOfDay(), hasta.plusDays(1).atStartOfDay()).stream()
                .map(InventarioService::convertirADto)
                .toList();
    }

    /** Registra una factura: suma el stock y reemplaza el costo de cada producto (RF-10, RN-05). */
    @Transactional
    public IngresoDTO registrarIngreso(IngresoRequest datos, Integer idUsuario) {
        String numeroFactura = datos.getNumeroFactura().strip();
        if (ingresoRepository.existsByProveedorIdProveedorAndNumeroFactura(datos.getIdProveedor(), numeroFactura)) {
            throw new ReglaNegocioException("Esa factura del proveedor ya está registrada");
        }
        Proveedor proveedor = buscarProveedor(datos.getIdProveedor());
        if (!proveedor.getActivo()) {
            throw new ReglaNegocioException("El proveedor elegido está desactivado");
        }
        Usuario usuario = buscarUsuario(idUsuario);
        List<Integer> ids = datos.getLineas().stream().map(LineaIngresoRequest::getIdProducto).toList();
        if (ids.stream().distinct().count() < ids.size()) {
            throw new ReglaNegocioException("Un producto está repetido; sume sus cantidades en una sola línea");
        }
        Map<Integer, Producto> productos = bloquearProductos(ids);

        Ingreso ingreso = new Ingreso();
        // La hora se toma con los productos ya bloqueados: su orden decide qué costo queda al anular (A9, E23).
        ingreso.setFechaRegistro(LocalDateTime.now());
        ingreso.setProveedor(proveedor);
        ingreso.setUsuarioRegistro(usuario);
        ingreso.setNumeroFactura(numeroFactura);
        ingreso.setFechaFactura(datos.getFechaFactura());
        ingreso.setTotalIngreso(datos.getTotalIngreso());
        for (LineaIngresoRequest linea : datos.getLineas()) {
            agregarLinea(ingreso, linea, productos.get(linea.getIdProducto()));
        }
        return convertirADto(ingresoRepository.save(ingreso));
    }

    /** Anula un ingreso: resta el stock y devuelve el costo que corresponde (RF-11, RN-10). */
    @Transactional
    public IngresoDTO anularIngreso(Integer idIngreso, String motivo) {
        Ingreso ingreso = ingresoRepository.findById(idIngreso)
                .orElseThrow(() -> new RecursoNoEncontradoException("El ingreso no existe"));
        if (ingreso.getEstadoIngreso() == EstadoIngreso.ANULADO) {
            throw new ReglaNegocioException("El ingreso ya está anulado");
        }
        Map<Integer, Producto> productos = bloquearProductos(ingreso.getDetalles().stream()
                .map(detalle -> detalle.getProducto().getIdProducto())
                .toList());

        // Si otra persona lo anuló mientras se esperaba el bloqueo, la base rechaza este cambio (A9, F05).
        ingreso.anular(motivo.strip());
        ingresoRepository.saveAndFlush(ingreso);
        for (DetalleIngreso detalle : ingreso.getDetalles()) {
            Producto producto = productos.get(detalle.getProducto().getIdProducto());
            descontarStock(producto, detalle.getCantidad());
            ingresoRepository.costoARestaurar(producto.getIdProducto(), idIngreso).ifPresent(producto::setCosto);
        }
        return convertirADto(ingreso);
    }

    /** Registra la baja de productos dañados o vencidos (RF-12). */
    @Transactional
    public MovimientoDTO registrarMovimiento(MovimientoRequest datos, Integer idUsuario) {
        // El inventario inicial y el conteo físico esperan la aprobación de la solicitud de cambio SC-01.
        if (datos.getTipoMovimiento() != TipoMovimiento.BAJA) {
            throw new ReglaNegocioException("Por ahora solo se pueden registrar bajas");
        }
        Usuario usuario = buscarUsuario(idUsuario);
        Producto producto = bloquearProductos(List.of(datos.getIdProducto())).get(datos.getIdProducto());
        descontarStock(producto, datos.getCantidad());
        return guardarMovimiento(producto, usuario, TipoMovimiento.BAJA, -datos.getCantidad(), datos.getMotivo().strip());
    }

    /** Abre paquetes: resta los paquetes y suma sus unidades al producto suelto (RF-13, RN-04). */
    @Transactional
    public List<MovimientoDTO> abrirPaquete(AperturaPaqueteRequest datos, Integer idUsuario) {
        Usuario usuario = buscarUsuario(idUsuario);
        Integer idSuelto = datos.getIdProductoSuelto();
        Integer idPaquete = productoRepository.buscarIdPaquete(idSuelto)
                .orElseThrow(() -> new ReglaNegocioException("El producto elegido no se vende suelto de un paquete"));
        Map<Integer, Producto> productos = bloquearProductos(List.of(idSuelto, idPaquete));
        Producto suelto = productos.get(idSuelto);
        Producto paquete = productos.get(idPaquete);
        if (!suelto.esSuelto() || !suelto.getProductoPaquete().getIdProducto().equals(idPaquete)) {
            throw new ReglaNegocioException("El paquete de este producto acaba de cambiar; inténtelo de nuevo");
        }

        int unidades = Math.multiplyExact(datos.getPaquetes(), suelto.getUnidadesPorPaquete());
        descontarStock(paquete, datos.getPaquetes());
        suelto.aumentarStock(unidades);
        return List.of(
                guardarMovimiento(paquete, usuario, TipoMovimiento.APERTURA_SALIDA, -datos.getPaquetes(), null),
                guardarMovimiento(suelto, usuario, TipoMovimiento.APERTURA_ENTRADA, unidades, null));
    }

    /** Anota un producto que no hay; si ya está pendiente, le suma un pedido (RF-15). */
    @Transactional
    public SolicitudDTO anotarSolicitud(SolicitudRequest datos, Integer idUsuario) {
        String descripcion = datos.getDescripcionProducto().strip();
        return solicitudRepository
                .findFirstByDescripcionProductoIgnoreCaseAndEstadoSolicitudOrderByIdSolicitud(
                        descripcion, EstadoSolicitud.PENDIENTE)
                .map(pendiente -> {
                    pendiente.registrarNuevaSolicitud();
                    return convertirADto(pendiente);
                })
                .orElseGet(() -> crearSolicitud(descripcion, datos.getIdProducto(), idUsuario));
    }

    /** Quita una solicitud de la lista de pendientes (RF-15). */
    @Transactional
    public void atenderSolicitud(Integer idSolicitud) {
        solicitudRepository.findById(idSolicitud)
                .orElseThrow(() -> new RecursoNoEncontradoException("La solicitud no existe"))
                .atender();
    }

    /** Lista las solicitudes pendientes, primero las más pedidas (RF-15). */
    @Transactional(readOnly = true)
    public List<SolicitudDTO> listarSolicitudesPendientes() {
        return solicitudRepository.findByEstadoSolicitudOrderByNumeroSolicitudesDesc(EstadoSolicitud.PENDIENTE)
                .stream()
                .map(InventarioService::convertirADto)
                .toList();
    }

    /** Lista los productos activos con stock igual o menor al mínimo (RF-14). */
    @Transactional(readOnly = true)
    public List<StockBajoDTO> listarStockBajo() {
        return productoRepository.buscarStockBajo().stream()
                .map(producto -> new StockBajoDTO(
                        producto.getIdProducto(),
                        producto.getNombreProducto(),
                        producto.getCategoria().getNombreCategoria(),
                        producto.getStock(),
                        producto.getStockMinimo()))
                .toList();
    }

    private static void agregarLinea(Ingreso ingreso, LineaIngresoRequest linea, Producto producto) {
        if (!producto.getActivo()) {
            throw new ReglaNegocioException("El producto " + producto.getNombreProducto() + " está desactivado");
        }
        DetalleIngreso detalle = new DetalleIngreso();
        detalle.setProducto(producto);
        detalle.setCantidad(linea.getCantidad());
        detalle.setCostoUnitario(linea.getCostoUnitario());
        detalle.setCostoAnterior(producto.getCosto());
        ingreso.agregarDetalle(detalle);
        producto.aumentarStock(linea.getCantidad());
        producto.setCosto(linea.getCostoUnitario());
    }

    /** Bloquea los productos en orden de id. Debe ser su primera lectura en la transacción. */
    private Map<Integer, Producto> bloquearProductos(List<Integer> ids) {
        Map<Integer, Producto> productos = productoRepository.bloquearParaActualizar(ids).stream()
                .collect(Collectors.toMap(Producto::getIdProducto, Function.identity()));
        if (!productos.keySet().containsAll(ids)) {
            throw new RecursoNoEncontradoException(PRODUCTO_INEXISTENTE);
        }
        return productos;
    }

    private static void descontarStock(Producto producto, int cantidad) {
        if (producto.getStock() < cantidad) {
            throw new ReglaNegocioException("No hay stock suficiente de %s: hay %d y se necesitan %d"
                    .formatted(producto.getNombreProducto(), producto.getStock(), cantidad));
        }
        producto.descontarStock(cantidad);
    }

    private MovimientoDTO guardarMovimiento(
            Producto producto, Usuario usuario, TipoMovimiento tipo, int cantidad, String motivo) {
        MovimientoInventario movimiento = new MovimientoInventario();
        movimiento.setProducto(producto);
        movimiento.setUsuario(usuario);
        movimiento.setTipoMovimiento(tipo);
        movimiento.setCantidad(cantidad);
        movimiento.setStockResultante(producto.getStock());
        movimiento.setMotivo(motivo);
        movimientoRepository.save(movimiento);
        return new MovimientoDTO(
                movimiento.getIdMovimiento(), producto.getNombreProducto(), tipo, cantidad, producto.getStock());
    }

    private SolicitudDTO crearSolicitud(String descripcion, Integer idProducto, Integer idUsuario) {
        ProductoSolicitado solicitud = new ProductoSolicitado();
        solicitud.setDescripcionProducto(descripcion);
        solicitud.setUsuario(buscarUsuario(idUsuario));
        if (idProducto != null) {
            solicitud.setProducto(productoRepository.findById(idProducto)
                    .orElseThrow(() -> new RecursoNoEncontradoException(PRODUCTO_INEXISTENTE)));
        }
        return convertirADto(solicitudRepository.save(solicitud));
    }

    private Proveedor buscarProveedor(Integer idProveedor) {
        return proveedorRepository.findById(idProveedor)
                .orElseThrow(() -> new RecursoNoEncontradoException("El proveedor no existe"));
    }

    private Usuario buscarUsuario(Integer idUsuario) {
        return usuarioRepository.findById(idUsuario)
                .orElseThrow(() -> new RecursoNoEncontradoException("El usuario no existe"));
    }

    private static String vacioANulo(String texto) {
        return texto == null || texto.isBlank() ? null : texto.strip();
    }

    private static ProveedorDTO convertirADto(Proveedor proveedor) {
        return new ProveedorDTO(
                proveedor.getIdProveedor(),
                proveedor.getNombreProveedor(),
                proveedor.getTelefono(),
                proveedor.getRuc(),
                proveedor.getActivo());
    }

    private static IngresoDTO convertirADto(Ingreso ingreso) {
        return new IngresoDTO(
                ingreso.getIdIngreso(),
                ingreso.getProveedor().getNombreProveedor(),
                ingreso.getNumeroFactura(),
                ingreso.getFechaRegistro(),
                ingreso.getTotalIngreso(),
                ingreso.getEstadoIngreso());
    }

    private static SolicitudDTO convertirADto(ProductoSolicitado solicitud) {
        return new SolicitudDTO(
                solicitud.getIdSolicitud(),
                solicitud.getDescripcionProducto(),
                solicitud.getNumeroSolicitudes(),
                solicitud.getFechaUltimaSolicitud());
    }
}
