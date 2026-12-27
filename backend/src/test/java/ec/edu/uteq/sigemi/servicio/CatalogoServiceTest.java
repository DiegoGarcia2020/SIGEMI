package ec.edu.uteq.sigemi.servicio;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertNull;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.Mockito.lenient;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.verifyNoInteractions;
import static org.mockito.Mockito.when;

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
import java.util.Optional;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.test.util.ReflectionTestUtils;

@ExtendWith(MockitoExtension.class)
class CatalogoServiceTest {

    @Mock
    private CategoriaRepository categoriaRepository;

    @Mock
    private ProductoRepository productoRepository;

    @InjectMocks
    private CatalogoService catalogoService;

    private Categoria categoria;

    @BeforeEach
    void preparar() {
        categoria = crearCategoria(1, "Bebidas");
        lenient().when(categoriaRepository.findById(1)).thenReturn(Optional.of(categoria));
        lenient().when(categoriaRepository.saveAndFlush(any())).thenAnswer(llamada -> llamada.getArgument(0));
        lenient().when(productoRepository.saveAndFlush(any())).thenAnswer(llamada -> llamada.getArgument(0));
    }

    @Test
    void buscarPorCodigo_productoInexistente_lanzaNoEncontrado() {
        when(productoRepository.findByCodigoBarrasAndActivoTrue("999")).thenReturn(Optional.empty());

        assertThrows(RecursoNoEncontradoException.class, () -> catalogoService.buscarPorCodigo("999"));
    }

    @Test
    void buscarPorCodigo_stockEnElMinimo_avisaStockBajo() {
        Producto producto = crearProducto(10, 5);
        when(productoRepository.findByCodigoBarrasAndActivoTrue("786")).thenReturn(Optional.of(producto));

        ProductoDTO encontrado = catalogoService.buscarPorCodigo(" 786 ");

        assertTrue(encontrado.isStockBajo());
        assertEquals("Bebidas", encontrado.getCategoria());
    }

    @Test
    void buscarPorCodigo_productoSuelto_incluyeSuPaquete() {
        Producto suelto = crearProducto(10, 0);
        suelto.setProductoPaquete(crearProducto(20, 3));
        suelto.setUnidadesPorPaquete(50);
        when(productoRepository.findByCodigoBarrasAndActivoTrue("786")).thenReturn(Optional.of(suelto));

        ProductoDTO encontrado = catalogoService.buscarPorCodigo("786");

        assertEquals(20, encontrado.getIdProductoPaquete());
        assertEquals(50, encontrado.getUnidadesPorPaquete());
        assertEquals(3, encontrado.getStockPaquete());
    }

    @Test
    void buscarPorCodigo_productoQueNoEsSuelto_dejaNulosLosDatosDelPaquete() {
        when(productoRepository.findByCodigoBarrasAndActivoTrue("786"))
                .thenReturn(Optional.of(crearProducto(10, 9)));

        ProductoDTO encontrado = catalogoService.buscarPorCodigo("786");

        assertNull(encontrado.getIdProductoPaquete());
        assertNull(encontrado.getUnidadesPorPaquete());
        assertNull(encontrado.getStockPaquete());
    }

    @Test
    void buscarPorNombre_textoConComodines_losEscapa() {
        when(productoRepository.buscar("50\\% a\\_b \\\\")).thenReturn(List.of(crearProducto(10, 9)));

        assertEquals(1, catalogoService.buscarPorNombre(" 50% a_b \\ ").size());
    }

    @Test
    void buscarPorNombre_textoEnBlanco_noConsultaLaBase() {
        assertTrue(catalogoService.buscarPorNombre("   ").isEmpty());
        verifyNoInteractions(productoRepository);
    }

    @Test
    void guardarCategoria_nombreRepetido_lanzaReglaNegocio() {
        when(categoriaRepository.existsByNombreCategoriaIgnoreCase("bebidas")).thenReturn(true);
        CategoriaDTO datos = new CategoriaDTO(null, "bebidas", null);

        assertThrows(ReglaNegocioException.class, () -> catalogoService.guardarCategoria(null, datos));
    }

    @Test
    void guardarCategoria_soloCambianMayusculas_laActualiza() {
        CategoriaDTO guardada = catalogoService.guardarCategoria(1, new CategoriaDTO(null, "BEBIDAS", null));

        assertEquals(new CategoriaDTO(1, "BEBIDAS", true), guardada);
    }

    @Test
    void desactivarCategoria_categoriaActiva_laConserva() {
        catalogoService.desactivarCategoria(1);

        assertFalse(categoria.getActivo());
    }

    @Test
    void guardarProducto_sinStockMinimo_usaCincoYEmpiezaSinStock() {
        ProductoDetalleDTO guardado = catalogoService.guardarProducto(null, datos(1, null, null));

        assertEquals(5, guardado.getStockMinimo());
        assertEquals(0, guardado.getStock());
        assertNull(guardado.getIdProductoPaquete());
    }

    @Test
    void guardarProducto_productoExistente_noCambiaSuStock() {
        when(productoRepository.bloquearParaActualizar(List.of(10))).thenReturn(List.of(crearProducto(10, 37)));

        assertEquals(37, catalogoService.guardarProducto(10, datos(1, null, null)).getStock());
    }

    @Test
    void guardarProducto_productoInexistente_lanzaNoEncontrado() {
        when(productoRepository.bloquearParaActualizar(List.of(10))).thenReturn(List.of());
        ProductoRequest datos = datos(1, null, null);

        assertThrows(RecursoNoEncontradoException.class, () -> catalogoService.guardarProducto(10, datos));
    }

    @Test
    void guardarProducto_sueltoConPaquete_losRelaciona() {
        when(productoRepository.bloquearParaActualizar(List.of(20))).thenReturn(List.of(crearProducto(20, 3)));

        ProductoDetalleDTO guardado = catalogoService.guardarProducto(null, datos(1, 20, 12));

        assertEquals(20, guardado.getIdProductoPaquete());
        assertEquals(12, guardado.getUnidadesPorPaquete());
    }

    @Test
    void guardarProducto_datosDePaqueteIncompletos_lanzaReglaNegocio() {
        for (ProductoRequest datos : List.of(datos(1, 20, null), datos(1, null, 12), datos(1, 20, 1))) {
            assertThrows(ReglaNegocioException.class, () -> catalogoService.guardarProducto(null, datos));
        }
    }

    @Test
    void guardarProducto_paqueteQueEsSuelto_lanzaReglaNegocio() {
        Producto suelto = crearProducto(20, 3);
        suelto.setProductoPaquete(crearProducto(30, 1));
        when(productoRepository.bloquearParaActualizar(List.of(20))).thenReturn(List.of(suelto));
        ProductoRequest datos = datos(1, 20, 12);

        assertThrows(ReglaNegocioException.class, () -> catalogoService.guardarProducto(null, datos));
    }

    @Test
    void guardarProducto_esSuPropioPaquete_lanzaReglaNegocio() {
        when(productoRepository.bloquearParaActualizar(List.of(10))).thenReturn(List.of(crearProducto(10, 3)));
        ProductoRequest datos = datos(1, 10, 12);

        assertThrows(ReglaNegocioException.class, () -> catalogoService.guardarProducto(10, datos));
    }

    @Test
    void guardarProducto_categoriaDesactivada_soloLaAceptaSiYaLaTenia() {
        categoria.setActivo(false);
        when(productoRepository.bloquearParaActualizar(List.of())).thenReturn(List.of());
        when(productoRepository.bloquearParaActualizar(List.of(10))).thenReturn(List.of(crearProducto(10, 3)));
        ProductoRequest datos = datos(1, null, null);

        assertThrows(ReglaNegocioException.class, () -> catalogoService.guardarProducto(null, datos));
        assertEquals(1, catalogoService.guardarProducto(10, datos).getIdCategoria());
    }

    @Test
    void cambiarPrecio_productoExistente_loBloqueaYCambiaSoloElPrecio() {
        when(productoRepository.bloquearParaActualizar(List.of(10))).thenReturn(List.of(crearProducto(10, 3)));

        ProductoDetalleDTO cambiado = catalogoService.cambiarPrecio(10, new BigDecimal("2.75"));

        assertEquals(new BigDecimal("2.75"), cambiado.getPrecioVenta());
        assertEquals(new BigDecimal("1.00"), cambiado.getCosto());
        verify(productoRepository).bloquearParaActualizar(List.of(10));
    }

    @Test
    void desactivarProducto_productoActivo_loConserva() {
        Producto producto = crearProducto(10, 3);
        when(productoRepository.bloquearParaActualizar(List.of(10))).thenReturn(List.of(producto));

        catalogoService.desactivarProducto(10);

        assertFalse(producto.getActivo());
    }

    @Test
    void reactivarProducto_productoDesactivado_conservaStockYPrecio() {
        Producto producto = crearProducto(10, 3);
        producto.setActivo(false);
        when(productoRepository.bloquearParaActualizar(List.of(10))).thenReturn(List.of(producto));

        ProductoDetalleDTO reactivado = catalogoService.reactivarProducto(10);

        assertTrue(reactivado.getActivo());
        assertEquals(3, reactivado.getStock());
        assertEquals(new BigDecimal("1.50"), reactivado.getPrecioVenta());
    }

    @Test
    void guardarCategoria_desactivadaConActivoVerdadero_laReactiva() {
        categoria.setActivo(false);

        assertTrue(catalogoService.guardarCategoria(1, new CategoriaDTO(1, "Bebidas", true)).getActivo());
    }

    private static ProductoRequest datos(Integer idCategoria, Integer idPaquete, Integer unidades) {
        return new ProductoRequest("786", "Agua 500 ml", idCategoria,
                new BigDecimal("1.00"), new BigDecimal("1.50"), null, idPaquete, unidades);
    }

    private static Categoria crearCategoria(Integer idCategoria, String nombre) {
        Categoria categoria = new Categoria();
        ReflectionTestUtils.setField(categoria, "idCategoria", idCategoria);
        categoria.setNombreCategoria(nombre);
        return categoria;
    }

    private Producto crearProducto(Integer idProducto, int stock) {
        Producto producto = new Producto();
        ReflectionTestUtils.setField(producto, "idProducto", idProducto);
        producto.setCategoria(categoria);
        producto.setCodigoBarras("786");
        producto.setNombreProducto("Agua 500 ml");
        producto.setCosto(new BigDecimal("1.00"));
        producto.setPrecioVenta(new BigDecimal("1.50"));
        producto.setStock(stock);
        return producto;
    }
}
