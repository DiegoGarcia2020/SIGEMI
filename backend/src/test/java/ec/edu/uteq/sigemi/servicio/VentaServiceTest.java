package ec.edu.uteq.sigemi.servicio;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNull;
import static org.junit.jupiter.api.Assertions.assertSame;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.anyList;
import static org.mockito.Mockito.inOrder;
import static org.mockito.Mockito.lenient;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.verifyNoInteractions;
import static org.mockito.Mockito.when;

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
import java.util.List;
import java.util.Optional;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.ArgumentCaptor;
import org.mockito.InOrder;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.test.util.ReflectionTestUtils;

@ExtendWith(MockitoExtension.class)
class VentaServiceTest {

    private static final Integer ID_USUARIO = 1;

    @Mock
    private VentaRepository ventaRepository;

    @Mock
    private ProductoRepository productoRepository;

    @Mock
    private UsuarioRepository usuarioRepository;

    @Mock
    private CajaService cajaService;

    @InjectMocks
    private VentaService ventaService;

    private Usuario usuario;
    private Caja caja;
    private Producto producto;

    @BeforeEach
    void preparar() {
        usuario = new Usuario();
        usuario.setNombreCompleto("Ana Prueba");
        caja = crearCaja(4);
        producto = new Producto();
        ReflectionTestUtils.setField(producto, "idProducto", 10);
        producto.setNombreProducto("Agua");
        producto.setCosto(new BigDecimal("0.80"));
        producto.setPrecioVenta(new BigDecimal("1.25"));
        producto.setStock(3);
        lenient().when(cajaService.obtenerCajaAbierta()).thenReturn(caja);
        lenient().when(usuarioRepository.findById(ID_USUARIO)).thenReturn(Optional.of(usuario));
        lenient().when(productoRepository.bloquearParaActualizar(List.of(10))).thenReturn(List.of(producto));
        lenient().when(ventaRepository.save(any())).thenAnswer(llamada -> llamada.getArgument(0));
        lenient().when(ventaRepository.saveAndFlush(any())).thenAnswer(llamada -> llamada.getArgument(0));
    }

    @Test
    void confirmarVenta_enEfectivo_descuentaStockYCalculaElCambio() {
        VentaDTO venta = ventaService.confirmarVenta(efectivo("5.00", linea(3)), ID_USUARIO);

        assertEquals(new BigDecimal("3.75"), venta.getTotalVenta());
        assertEquals(new BigDecimal("1.25"), venta.getCambio());
        assertEquals(0, producto.getStock());
        DetalleVenta detalle = ventaGuardada().getDetalles().getFirst();
        assertEquals(new BigDecimal("1.25"), detalle.getPrecioUnitario());
        assertEquals(new BigDecimal("0.80"), detalle.getCostoUnitario());
    }

    @Test
    void confirmarVenta_siempre_bloqueaLaCajaAntesQueLosProductos() {
        ventaService.confirmarVenta(efectivo("5.00", linea(1)), ID_USUARIO);

        InOrder orden = inOrder(cajaService, productoRepository);
        orden.verify(cajaService).obtenerCajaAbierta();
        orden.verify(productoRepository).bloquearParaActualizar(List.of(10));
    }

    @Test
    void confirmarVenta_masDeLoQueHay_diceCuantasQuedan() {
        VentaRequest datos = efectivo("9.00", linea(4));

        ReglaNegocioException error = assertThrows(ReglaNegocioException.class,
                () -> ventaService.confirmarVenta(datos, ID_USUARIO));

        assertEquals("Solo hay 3 unidades de Agua", error.getMessage());
        verify(ventaRepository, never()).save(any());
    }

    @Test
    void confirmarVenta_montoInsuficienteOAusente_lanzaReglaNegocio() {
        VentaRequest insuficiente = efectivo("1.24", linea(1));
        VentaRequest ausente = new VentaRequest(FormaPago.EFECTIVO, null, null, null, List.of(linea(1)));

        assertThrows(ReglaNegocioException.class, () -> ventaService.confirmarVenta(insuficiente, ID_USUARIO));
        assertThrows(ReglaNegocioException.class, () -> ventaService.confirmarVenta(ausente, ID_USUARIO));
    }

    @Test
    void confirmarVenta_transferenciaConfirmada_guardaLaReferenciaYNoElMonto() {
        ventaService.confirmarVenta(transferencia(" 000458 ", true), ID_USUARIO);

        Venta venta = ventaGuardada();
        assertEquals("000458", venta.getReferenciaTransferencia());
        assertNull(venta.getMontoRecibido());
        assertEquals(true, venta.getTransferenciaConfirmada());
    }

    @Test
    void confirmarVenta_transferenciaSinReferencia_laDejaNula() {
        assertNull(ventaService.confirmarVenta(transferencia("  ", true), ID_USUARIO).getReferenciaTransferencia());
    }

    @Test
    void confirmarVenta_transferenciaSinConfirmar_lanzaReglaNegocio() {
        VentaRequest datos = transferencia("000458", null);

        assertThrows(ReglaNegocioException.class, () -> ventaService.confirmarVenta(datos, ID_USUARIO));
    }

    @Test
    void confirmarVenta_productoRepetido_noBloqueaNada() {
        VentaRequest datos = efectivo("9.00", linea(1), linea(1));

        assertThrows(ReglaNegocioException.class, () -> ventaService.confirmarVenta(datos, ID_USUARIO));
        verifyNoInteractions(cajaService, productoRepository);
    }

    @Test
    void confirmarVenta_productoDesactivado_lanzaReglaNegocio() {
        producto.setActivo(false);
        VentaRequest datos = efectivo("9.00", linea(1));

        assertThrows(ReglaNegocioException.class, () -> ventaService.confirmarVenta(datos, ID_USUARIO));
    }

    @Test
    void confirmarVenta_productoInexistente_lanzaNoEncontrado() {
        when(productoRepository.bloquearParaActualizar(List.of(10))).thenReturn(List.of());
        VentaRequest datos = efectivo("9.00", linea(1));

        assertThrows(RecursoNoEncontradoException.class, () -> ventaService.confirmarVenta(datos, ID_USUARIO));
    }

    @Test
    void anularVenta_ventaDeLaCajaAbierta_reponeElStock() {
        Venta venta = prepararVenta(caja);

        VentaDTO anulada = ventaService.anularVenta(7, " Error de cobro ", ID_USUARIO);

        assertEquals(EstadoVenta.ANULADA, anulada.getEstadoVenta());
        assertEquals(5, producto.getStock());
        assertEquals("Error de cobro", venta.getMotivoAnulacion());
        assertSame(usuario, venta.getUsuarioAnulacion());
    }

    @Test
    void anularVenta_ventaDeOtraCaja_lanzaReglaNegocio() {
        prepararVenta(crearCaja(3));

        assertThrows(ReglaNegocioException.class, () -> ventaService.anularVenta(7, "Error", ID_USUARIO));
        verify(productoRepository, never()).bloquearParaActualizar(anyList());
    }

    @Test
    void anularVenta_ventaYaAnulada_noReponeOtraVezElStock() {
        prepararVenta(caja).anular(usuario, "Antes");

        assertThrows(ReglaNegocioException.class, () -> ventaService.anularVenta(7, "Error", ID_USUARIO));
        assertEquals(3, producto.getStock());
    }

    @Test
    void obtenerTicket_ventaExistente_traeLineasYCajero() {
        prepararVenta(caja);

        TicketDTO ticket = ventaService.obtenerTicket(7);

        assertEquals("Ana Prueba", ticket.getCajero());
        assertEquals(new BigDecimal("2.50"), ticket.getLineas().getFirst().getSubtotal());
        assertEquals(new BigDecimal("0.50"), ticket.getCambio());
    }

    @Test
    void obtenerTicket_ventaInexistente_lanzaNoEncontrado() {
        when(ventaRepository.findById(7)).thenReturn(Optional.empty());

        assertThrows(RecursoNoEncontradoException.class, () -> ventaService.obtenerTicket(7));
    }

    private Venta prepararVenta(Caja cajaDeLaVenta) {
        DetalleVenta detalle = new DetalleVenta();
        ReflectionTestUtils.setField(detalle, "idDetalleVenta", 1);
        detalle.setProducto(producto);
        detalle.setCantidad(2);
        detalle.setPrecioUnitario(new BigDecimal("1.25"));
        detalle.setCostoUnitario(new BigDecimal("0.80"));
        Venta venta = new Venta();
        venta.setCaja(cajaDeLaVenta);
        venta.setUsuarioVenta(usuario);
        venta.setFormaPago(FormaPago.EFECTIVO);
        venta.setMontoRecibido(new BigDecimal("3.00"));
        venta.setTotalVenta(new BigDecimal("2.50"));
        venta.agregarDetalle(detalle);
        when(ventaRepository.findById(7)).thenReturn(Optional.of(venta));
        return venta;
    }

    private Venta ventaGuardada() {
        ArgumentCaptor<Venta> guardada = ArgumentCaptor.forClass(Venta.class);
        verify(ventaRepository).save(guardada.capture());
        return guardada.getValue();
    }

    private static Caja crearCaja(Integer idCaja) {
        Caja caja = new Caja();
        ReflectionTestUtils.setField(caja, "idCaja", idCaja);
        return caja;
    }

    private static LineaVentaRequest linea(int cantidad) {
        return new LineaVentaRequest(10, cantidad);
    }

    private static VentaRequest efectivo(String recibido, LineaVentaRequest... lineas) {
        return new VentaRequest(FormaPago.EFECTIVO, new BigDecimal(recibido), "ignorada", true, List.of(lineas));
    }

    private static VentaRequest transferencia(String referencia, Boolean confirmada) {
        return new VentaRequest(
                FormaPago.TRANSFERENCIA, new BigDecimal("9.00"), referencia, confirmada, List.of(linea(1)));
    }
}
