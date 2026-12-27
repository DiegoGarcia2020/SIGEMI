package ec.edu.uteq.sigemi.servicio;

import ec.edu.uteq.sigemi.dto.LineaTicketDTO;
import ec.edu.uteq.sigemi.dto.LineaVentaRequest;
import ec.edu.uteq.sigemi.dto.TicketDTO;
import ec.edu.uteq.sigemi.dto.VentaDTO;
import ec.edu.uteq.sigemi.dto.VentaRequest;
import ec.edu.uteq.sigemi.modelo.Caja;
import ec.edu.uteq.sigemi.modelo.DetalleVenta;
import ec.edu.uteq.sigemi.modelo.EstadoVenta;
import ec.edu.uteq.sigemi.modelo.FormaPago;
import ec.edu.uteq.sigemi.modelo.Producto;
import ec.edu.uteq.sigemi.modelo.Usuario;
import ec.edu.uteq.sigemi.modelo.Venta;
import ec.edu.uteq.sigemi.repositorio.ProductoRepository;
import ec.edu.uteq.sigemi.repositorio.UsuarioRepository;
import ec.edu.uteq.sigemi.repositorio.VentaRepository;
import java.math.BigDecimal;
import java.util.Comparator;
import java.util.List;
import java.util.Map;
import java.util.function.Function;
import java.util.stream.Collectors;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

/** Confirmación, ticket y anulación de ventas (VC-3 a VC-6). */
@Service
@RequiredArgsConstructor
public class VentaService {

    private final VentaRepository ventaRepository;
    private final ProductoRepository productoRepository;
    private final UsuarioRepository usuarioRepository;
    private final CajaService cajaService;

    /** Guarda la venta y descuenta el stock en una sola operación (RF-19, RNF-07). */
    @Transactional
    public VentaDTO confirmarVenta(VentaRequest datos, Integer idUsuario) {
        List<Integer> ids = datos.getLineas().stream().map(LineaVentaRequest::getIdProducto).toList();
        if (ids.stream().distinct().count() < ids.size()) {
            throw new ReglaNegocioException("Un producto está repetido; sume sus cantidades en una sola línea");
        }
        // Siempre primero la caja y después los productos, para evitar interbloqueos (A9, E03).
        Caja caja = cajaService.obtenerCajaAbierta();
        Usuario usuario = buscarUsuario(idUsuario);
        Map<Integer, Producto> productos = bloquearProductos(ids);

        Venta venta = new Venta();
        venta.setCaja(caja);
        venta.setUsuarioVenta(usuario);
        for (LineaVentaRequest linea : datos.getLineas()) {
            agregarLinea(venta, linea, productos.get(linea.getIdProducto()));
        }
        venta.setTotalVenta(venta.calcularTotal());
        registrarPago(venta, datos);
        return convertirADto(ventaRepository.save(venta));
    }

    /** Anula una venta de la caja abierta y repone el stock (RF-21, RN-10). */
    @Transactional
    public VentaDTO anularVenta(Integer idVenta, String motivo, Integer idAdministrador) {
        Caja cajaAbierta = cajaService.obtenerCajaAbierta();
        Venta venta = buscarVenta(idVenta);
        if (!venta.getCaja().getIdCaja().equals(cajaAbierta.getIdCaja())) {
            throw new ReglaNegocioException("Solo se anulan ventas de la caja abierta");
        }
        if (venta.getEstadoVenta() == EstadoVenta.ANULADA) {
            throw new ReglaNegocioException("La venta ya está anulada");
        }
        Usuario administrador = buscarUsuario(idAdministrador);

        Map<Integer, Producto> productos = bloquearProductos(venta.getDetalles().stream()
                .map(detalle -> detalle.getProducto().getIdProducto())
                .toList());
        for (DetalleVenta detalle : venta.getDetalles()) {
            productos.get(detalle.getProducto().getIdProducto()).aumentarStock(detalle.getCantidad());
        }
        // Si otra persona la anuló mientras se esperaba, la base rechaza el cambio y se deshace todo (A9, F04).
        venta.anular(administrador, motivo.strip());
        return convertirADto(ventaRepository.saveAndFlush(venta));
    }

    /** Datos del ticket de una venta (RF-20). */
    @Transactional(readOnly = true)
    public TicketDTO obtenerTicket(Integer idVenta) {
        Venta venta = buscarVenta(idVenta);
        List<LineaTicketDTO> lineas = venta.getDetalles().stream()
                .sorted(Comparator.comparing(DetalleVenta::getIdDetalleVenta))
                .map(detalle -> new LineaTicketDTO(
                        detalle.getProducto().getNombreProducto(),
                        detalle.getCantidad(),
                        detalle.getPrecioUnitario(),
                        detalle.getSubtotal()))
                .toList();
        return new TicketDTO(
                venta.getIdVenta(),
                venta.getFechaVenta(),
                venta.getUsuarioVenta().getNombreCompleto(),
                lineas,
                venta.getTotalVenta(),
                venta.getMontoRecibido(),
                venta.getCambio(),
                venta.getReferenciaTransferencia());
    }

    /** Lista las ventas de una caja, de la más reciente a la más antigua (RF-21). */
    @Transactional(readOnly = true)
    public List<VentaDTO> listarVentasDeCaja(Integer idCaja) {
        return ventaRepository.findByCajaIdCajaOrderByFechaVentaDesc(idCaja).stream()
                .map(VentaService::convertirADto)
                .toList();
    }

    private static void agregarLinea(Venta venta, LineaVentaRequest linea, Producto producto) {
        if (!producto.getActivo()) {
            throw new ReglaNegocioException("El producto " + producto.getNombreProducto() + " está desactivado");
        }
        if (producto.getStock() < linea.getCantidad()) {
            String unidades = producto.getStock() == 1 ? "unidad" : "unidades";
            throw new ReglaNegocioException("Solo hay %d %s de %s"
                    .formatted(producto.getStock(), unidades, producto.getNombreProducto()));
        }
        // El precio y el costo se copian: si cambian después, esta venta los conserva (RF-08, RN-05).
        DetalleVenta detalle = new DetalleVenta();
        detalle.setProducto(producto);
        detalle.setCantidad(linea.getCantidad());
        detalle.setPrecioUnitario(producto.getPrecioVenta());
        detalle.setCostoUnitario(producto.getCosto());
        venta.agregarDetalle(detalle);
        producto.descontarStock(linea.getCantidad());
    }

    /** Efectivo o transferencia, uno por venta (RF-18, RN-09). */
    private static void registrarPago(Venta venta, VentaRequest datos) {
        venta.setFormaPago(datos.getFormaPago());
        if (datos.getFormaPago() == FormaPago.EFECTIVO) {
            BigDecimal recibido = datos.getMontoRecibido();
            if (recibido == null || recibido.compareTo(venta.getTotalVenta()) < 0) {
                throw new ReglaNegocioException("El monto recibido no cubre el total de "
                        + Formato.dinero(venta.getTotalVenta()));
            }
            venta.setMontoRecibido(recibido);
            return;
        }
        if (!Boolean.TRUE.equals(datos.getTransferenciaConfirmada())) {
            throw new ReglaNegocioException("Confirme que llegó el aviso del banco");
        }
        String referencia = datos.getReferenciaTransferencia();
        venta.setTransferenciaConfirmada(true);
        venta.setReferenciaTransferencia(referencia == null || referencia.isBlank() ? null : referencia.strip());
    }

    /** Bloquea los productos en orden de id. Debe ser su primera lectura en la transacción. */
    private Map<Integer, Producto> bloquearProductos(List<Integer> ids) {
        Map<Integer, Producto> productos = productoRepository.bloquearParaActualizar(ids).stream()
                .collect(Collectors.toMap(Producto::getIdProducto, Function.identity()));
        if (!productos.keySet().containsAll(ids)) {
            throw new RecursoNoEncontradoException("El producto no existe");
        }
        return productos;
    }

    private Venta buscarVenta(Integer idVenta) {
        return ventaRepository.findById(idVenta)
                .orElseThrow(() -> new RecursoNoEncontradoException("La venta no existe"));
    }

    private Usuario buscarUsuario(Integer idUsuario) {
        return usuarioRepository.findById(idUsuario)
                .orElseThrow(() -> new RecursoNoEncontradoException("El usuario no existe"));
    }

    private static VentaDTO convertirADto(Venta venta) {
        return new VentaDTO(
                venta.getIdVenta(),
                venta.getFechaVenta(),
                venta.getTotalVenta(),
                venta.getFormaPago(),
                venta.getReferenciaTransferencia(),
                venta.getCambio(),
                venta.getEstadoVenta());
    }
}
