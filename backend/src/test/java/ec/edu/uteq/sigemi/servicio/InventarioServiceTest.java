package ec.edu.uteq.sigemi.servicio;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertNull;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.anyList;
import static org.mockito.Mockito.lenient;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.verifyNoInteractions;
import static org.mockito.Mockito.when;

import ec.edu.uteq.sigemi.dto.AperturaPaqueteRequest;
import ec.edu.uteq.sigemi.dto.IngresoDTO;
import ec.edu.uteq.sigemi.dto.IngresoRequest;
import ec.edu.uteq.sigemi.dto.LineaIngresoRequest;
import ec.edu.uteq.sigemi.dto.MovimientoDTO;
import ec.edu.uteq.sigemi.dto.MovimientoRequest;
import ec.edu.uteq.sigemi.dto.ProveedorDTO;
import ec.edu.uteq.sigemi.dto.SolicitudRequest;
import ec.edu.uteq.sigemi.modelo.Categoria;
import ec.edu.uteq.sigemi.modelo.DetalleIngreso;
import ec.edu.uteq.sigemi.modelo.EstadoIngreso;
import ec.edu.uteq.sigemi.modelo.EstadoSolicitud;
import ec.edu.uteq.sigemi.modelo.Ingreso;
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
import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Optional;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.ArgumentCaptor;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.test.util.ReflectionTestUtils;

@ExtendWith(MockitoExtension.class)
class InventarioServiceTest {

    private static final Integer ID_USUARIO = 1;

    @Mock
    private ProveedorRepository proveedorRepository;

    @Mock
    private IngresoRepository ingresoRepository;

    @Mock
    private ProductoRepository productoRepository;

    @Mock
    private MovimientoRepository movimientoRepository;

    @Mock
    private SolicitudRepository solicitudRepository;

    @Mock
    private UsuarioRepository usuarioRepository;

    @InjectMocks
    private InventarioService inventarioService;

    private Proveedor proveedor;
    private Producto producto;

    @BeforeEach
    void preparar() {
        proveedor = new Proveedor();
        proveedor.setNombreProveedor("Distribuidora");
        producto = crearProducto(10, 20);
        lenient().when(proveedorRepository.findById(3)).thenReturn(Optional.of(proveedor));
        lenient().when(proveedorRepository.save(any())).thenAnswer(llamada -> llamada.getArgument(0));
        lenient().when(usuarioRepository.findById(ID_USUARIO)).thenReturn(Optional.of(new Usuario()));
        lenient().when(ingresoRepository.save(any())).thenAnswer(llamada -> llamada.getArgument(0));
        lenient().when(productoRepository.bloquearParaActualizar(List.of(10))).thenReturn(List.of(producto));
    }

    @Test
    void guardarProveedor_soloConNombre_dejaVaciosLosDemasDatos() {
        ProveedorDTO guardado = inventarioService.guardarProveedor(
                null, new ProveedorDTO(null, " Nuevo ", "", " ", null));

        assertEquals("Nuevo", guardado.getNombreProveedor());
        assertNull(guardado.getTelefono());
        assertNull(guardado.getRuc());
        assertTrue(guardado.getActivo());
    }

    @Test
    void desactivarProveedor_proveedorActivo_loConserva() {
        inventarioService.desactivarProveedor(3);

        assertFalse(proveedor.getActivo());
    }

    @Test
    void listarIngresos_periodo_incluyeTodoElUltimoDia() {
        LocalDate dia = LocalDate.of(2026, 12, 25);

        inventarioService.listarIngresos(dia, dia);

        verify(ingresoRepository).listarPorPeriodo(dia.atStartOfDay(), dia.plusDays(1).atStartOfDay());
    }

    @Test
    void listarIngresos_periodoAlReves_lanzaDatosNoValidos() {
        LocalDate dia = LocalDate.of(2026, 12, 25);

        assertThrows(DatosNoValidosException.class, () -> inventarioService.listarIngresos(dia, dia.minusDays(1)));
    }

    @Test
    void registrarIngreso_datosValidos_sumaStockYReemplazaElCosto() {
        IngresoDTO registrado = inventarioService.registrarIngreso(factura(linea(10, 10, "1.20")), ID_USUARIO);

        assertEquals(30, producto.getStock());
        assertEquals(new BigDecimal("1.20"), producto.getCosto());
        assertEquals(EstadoIngreso.REGISTRADO, registrado.getEstadoIngreso());
        ArgumentCaptor<Ingreso> guardado = ArgumentCaptor.forClass(Ingreso.class);
        verify(ingresoRepository).save(guardado.capture());
        assertEquals(new BigDecimal("1.00"), guardado.getValue().getDetalles().getFirst().getCostoAnterior());
    }

    @Test
    void registrarIngreso_variosProductos_tomaLaHoraDespuesDeBloquearlos() {
        LocalDateTime[] horaDelBloqueo = new LocalDateTime[1];
        when(productoRepository.bloquearParaActualizar(List.of(10))).thenAnswer(llamada -> {
            Thread.sleep(20);
            horaDelBloqueo[0] = LocalDateTime.now();
            return List.of(producto);
        });

        IngresoDTO registrado = inventarioService.registrarIngreso(factura(linea(10, 1, "1.20")), ID_USUARIO);

        // Regresión de E23 (A9): con una hora anterior al bloqueo, la anulación devolvía un costo equivocado.
        assertFalse(registrado.getFechaRegistro().isBefore(horaDelBloqueo[0]));
    }

    @Test
    void registrarIngreso_facturaRepetida_noBloqueaNiGuarda() {
        when(ingresoRepository.existsByProveedorIdProveedorAndNumeroFactura(3, "F-1")).thenReturn(true);
        IngresoRequest datos = factura(linea(10, 1, "1.20"));

        assertThrows(ReglaNegocioException.class, () -> inventarioService.registrarIngreso(datos, ID_USUARIO));
        verifyNoInteractions(productoRepository);
    }

    @Test
    void registrarIngreso_proveedorDesactivado_lanzaReglaNegocio() {
        proveedor.setActivo(false);
        IngresoRequest datos = factura(linea(10, 1, "1.20"));

        assertThrows(ReglaNegocioException.class, () -> inventarioService.registrarIngreso(datos, ID_USUARIO));
    }

    @Test
    void registrarIngreso_productoRepetidoODesactivado_lanzaReglaNegocio() {
        IngresoRequest repetido = factura(linea(10, 1, "1.20"), linea(10, 2, "1.20"));
        assertThrows(ReglaNegocioException.class, () -> inventarioService.registrarIngreso(repetido, ID_USUARIO));

        producto.setActivo(false);
        IngresoRequest desactivado = factura(linea(10, 1, "1.20"));
        assertThrows(ReglaNegocioException.class, () -> inventarioService.registrarIngreso(desactivado, ID_USUARIO));
    }

    @Test
    void registrarIngreso_productoInexistente_lanzaNoEncontrado() {
        when(productoRepository.bloquearParaActualizar(List.of(99))).thenReturn(List.of());
        IngresoRequest datos = factura(linea(99, 1, "1.20"));

        assertThrows(RecursoNoEncontradoException.class, () -> inventarioService.registrarIngreso(datos, ID_USUARIO));
    }

    @Test
    void anularIngreso_ultimoIngreso_restaStockYDevuelveElCosto() {
        prepararIngreso(8);
        when(ingresoRepository.costoARestaurar(10, 5)).thenReturn(Optional.of(new BigDecimal("0.90")));

        IngresoDTO anulado = inventarioService.anularIngreso(5, " Duplicada ");

        assertEquals(EstadoIngreso.ANULADO, anulado.getEstadoIngreso());
        assertEquals(12, producto.getStock());
        assertEquals(new BigDecimal("0.90"), producto.getCosto());
    }

    @Test
    void anularIngreso_hayOtroPosterior_conservaElCosto() {
        prepararIngreso(8);
        when(ingresoRepository.costoARestaurar(10, 5)).thenReturn(Optional.empty());

        inventarioService.anularIngreso(5, "Duplicada");

        assertEquals(new BigDecimal("1.00"), producto.getCosto());
    }

    @Test
    void anularIngreso_yaSeVendio_explicaPorQue() {
        prepararIngreso(21);

        ReglaNegocioException error = assertThrows(ReglaNegocioException.class,
                () -> inventarioService.anularIngreso(5, "Duplicada"));

        assertEquals("No hay stock suficiente de Agua: hay 20 y se necesitan 21", error.getMessage());
    }

    @Test
    void anularIngreso_yaAnulado_lanzaReglaNegocio() {
        prepararIngreso(8).anular("Antes");

        assertThrows(ReglaNegocioException.class, () -> inventarioService.anularIngreso(5, "Duplicada"));
        verify(productoRepository, never()).bloquearParaActualizar(anyList());
    }

    @Test
    void registrarMovimiento_baja_restaStockYGuardaCantidadNegativa() {
        MovimientoDTO movimiento = inventarioService.registrarMovimiento(
                new MovimientoRequest(10, TipoMovimiento.BAJA, 5, "Vencido"), ID_USUARIO);

        assertEquals(-5, movimiento.getCantidad());
        assertEquals(15, movimiento.getStockResultante());
    }

    @Test
    void registrarMovimiento_masDeLoQueHay_lanzaReglaNegocio() {
        MovimientoRequest datos = new MovimientoRequest(10, TipoMovimiento.BAJA, 21, "Vencido");

        assertThrows(ReglaNegocioException.class, () -> inventarioService.registrarMovimiento(datos, ID_USUARIO));
        assertEquals(20, producto.getStock());
    }

    @Test
    void registrarMovimiento_tipoSinAprobar_lanzaReglaNegocio() {
        MovimientoRequest datos = new MovimientoRequest(10, TipoMovimiento.CONTEO_FISICO, 5, "Conteo");

        assertThrows(ReglaNegocioException.class, () -> inventarioService.registrarMovimiento(datos, ID_USUARIO));
    }

    @Test
    void abrirPaquete_unPaqueteDeCincuenta_sumaCincuentaSueltos() {
        Producto suelto = prepararSuelto();

        List<MovimientoDTO> movimientos = inventarioService.abrirPaquete(new AperturaPaqueteRequest(11, 1), ID_USUARIO);

        assertEquals(19, producto.getStock());
        assertEquals(50, suelto.getStock());
        assertEquals(List.of(-1, 50), movimientos.stream().map(MovimientoDTO::getCantidad).toList());
    }

    @Test
    void abrirPaquete_noHayPaquetesSuficientes_lanzaReglaNegocio() {
        Producto suelto = prepararSuelto();
        AperturaPaqueteRequest datos = new AperturaPaqueteRequest(11, 21);

        assertThrows(ReglaNegocioException.class, () -> inventarioService.abrirPaquete(datos, ID_USUARIO));
        assertEquals(0, suelto.getStock());
    }

    @Test
    void abrirPaquete_productoQueNoEsSuelto_lanzaReglaNegocio() {
        when(productoRepository.buscarIdPaquete(10)).thenReturn(Optional.empty());
        AperturaPaqueteRequest datos = new AperturaPaqueteRequest(10, 1);

        assertThrows(ReglaNegocioException.class, () -> inventarioService.abrirPaquete(datos, ID_USUARIO));
    }

    @Test
    void anotarSolicitud_yaPendiente_sumaUnPedido() {
        ProductoSolicitado pendiente = new ProductoSolicitado();
        when(solicitudRepository.findFirstByDescripcionProductoIgnoreCaseAndEstadoSolicitudOrderByIdSolicitud(
                "Pan", EstadoSolicitud.PENDIENTE)).thenReturn(Optional.of(pendiente));

        assertEquals(2, inventarioService.anotarSolicitud(new SolicitudRequest(" Pan ", null), ID_USUARIO)
                .getNumeroSolicitudes());
        verify(solicitudRepository, never()).save(any());
    }

    @Test
    void anotarSolicitud_productoNuevo_laCreaConUnPedido() {
        when(solicitudRepository.save(any())).thenAnswer(llamada -> llamada.getArgument(0));

        assertEquals(1, inventarioService.anotarSolicitud(new SolicitudRequest("Pan", null), ID_USUARIO)
                .getNumeroSolicitudes());
    }

    @Test
    void atenderSolicitud_solicitudPendiente_quedaAtendida() {
        ProductoSolicitado pendiente = new ProductoSolicitado();
        when(solicitudRepository.findById(7)).thenReturn(Optional.of(pendiente));

        inventarioService.atenderSolicitud(7);

        assertEquals(EstadoSolicitud.ATENDIDA, pendiente.getEstadoSolicitud());
    }

    @Test
    void listarStockBajo_productoEnElMinimo_loMuestra() {
        when(productoRepository.buscarStockBajo()).thenReturn(List.of(crearProducto(12, 5)));

        assertEquals(5, inventarioService.listarStockBajo().getFirst().getStock());
    }

    private Ingreso prepararIngreso(int cantidad) {
        DetalleIngreso detalle = new DetalleIngreso();
        detalle.setProducto(producto);
        detalle.setCantidad(cantidad);
        Ingreso ingreso = new Ingreso();
        ingreso.setProveedor(proveedor);
        ingreso.agregarDetalle(detalle);
        when(ingresoRepository.findById(5)).thenReturn(Optional.of(ingreso));
        return ingreso;
    }

    private Producto prepararSuelto() {
        Producto suelto = crearProducto(11, 0);
        suelto.setProductoPaquete(producto);
        suelto.setUnidadesPorPaquete(50);
        when(productoRepository.buscarIdPaquete(11)).thenReturn(Optional.of(10));
        when(productoRepository.bloquearParaActualizar(List.of(11, 10))).thenReturn(List.of(producto, suelto));
        return suelto;
    }

    private static IngresoRequest factura(LineaIngresoRequest... lineas) {
        return new IngresoRequest(3, " F-1 ", LocalDate.now(), new BigDecimal("12.00"), List.of(lineas));
    }

    private static LineaIngresoRequest linea(Integer idProducto, int cantidad, String costo) {
        return new LineaIngresoRequest(idProducto, cantidad, new BigDecimal(costo));
    }

    private static Producto crearProducto(Integer idProducto, int stock) {
        Producto producto = new Producto();
        ReflectionTestUtils.setField(producto, "idProducto", idProducto);
        producto.setCategoria(new Categoria());
        producto.setNombreProducto("Agua");
        producto.setCosto(new BigDecimal("1.00"));
        producto.setStock(stock);
        return producto;
    }
}
