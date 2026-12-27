package ec.edu.uteq.sigemi.servicio;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.anyList;
import static org.mockito.ArgumentMatchers.anyString;
import static org.mockito.ArgumentMatchers.contains;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.Mockito.lenient;
import static org.mockito.Mockito.mock;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.verifyNoInteractions;
import static org.mockito.Mockito.when;

import ec.edu.uteq.sigemi.dto.ReporteInventarioDTO;
import java.math.BigDecimal;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.ArgumentCaptor;
import org.mockito.Captor;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.jdbc.core.RowMapper;

@ExtendWith(MockitoExtension.class)
class ReporteServiceTest {

    private static final LocalDate DESDE = LocalDate.of(2026, 12, 1);
    private static final LocalDate HASTA = LocalDate.of(2026, 12, 25);

    @Mock
    private JdbcTemplate jdbcTemplate;

    @Mock
    private PdfService pdfService;

    @Captor
    private ArgumentCaptor<List<List<String>>> filas;

    @InjectMocks
    private ReporteService reporteService;

    @Test
    void reportes_periodoAlReves_lanzanDatosNoValidosSinConsultar() {
        assertThrows(DatosNoValidosException.class, () -> reporteService.reporteVentas(HASTA, DESDE));
        assertThrows(DatosNoValidosException.class, () -> reporteService.reporteMasVendidos(HASTA, DESDE));
        assertThrows(DatosNoValidosException.class, () -> reporteService.reporteBajas(HASTA, DESDE));
        verifyNoInteractions(jdbcTemplate, pdfService);
    }

    @Test
    void reporteVentas_dosDias_agregaElTotal() throws SQLException {
        ResultSet dia = mock(ResultSet.class);
        when(dia.getObject("fecha", LocalDate.class)).thenReturn(DESDE);
        when(dia.getInt("numero_ventas")).thenReturn(2);
        lenient().when(dia.getBigDecimal(anyString())).thenReturn(new BigDecimal("600.25"));
        simularConsulta("fn_reporte_ventas", dia, dia);

        reporteService.reporteVentas(DESDE, HASTA);

        verify(pdfService).generarReporte(
                eq("Ventas y ganancia del 01/12/2026 al 25/12/2026"), anyList(), filas.capture());
        assertEquals(
                List.of("Total", "4", "$1.200,50", "$1.200,50", "$1.200,50", "$1.200,50"), filas.getValue().getLast());
        assertEquals("01/12/2026", filas.getValue().getFirst().getFirst());
    }

    @Test
    void reporteVentas_sinVentas_noAgregaTotal() {
        reporteService.reporteVentas(DESDE, HASTA);

        verify(pdfService).generarReporte(anyString(), anyList(), eq(List.of()));
    }

    @Test
    void reporteMasVendidos_unProducto_loNumera() throws SQLException {
        ResultSet producto = mock(ResultSet.class);
        when(producto.getString("codigo_barras")).thenReturn("786");
        when(producto.getString("nombre_producto")).thenReturn("Agua");
        when(producto.getInt("unidades_vendidas")).thenReturn(12);
        when(producto.getBigDecimal(anyString())).thenReturn(new BigDecimal("6.00"));
        simularConsulta("fn_productos_mas_vendidos", producto);

        reporteService.reporteMasVendidos(DESDE, HASTA);

        verify(pdfService).generarReporte(anyString(), anyList(), filas.capture());
        assertEquals(List.of("1", "786", "Agua", "12", "$6,00", "$6,00"), filas.getValue().getFirst());
    }

    @Test
    void reporteBajas_unaBaja_muestraMotivoYUsuario() throws SQLException {
        ResultSet baja = mock(ResultSet.class);
        when(baja.getObject("fecha_movimiento", LocalDateTime.class)).thenReturn(DESDE.atTime(9, 30));
        when(baja.getString(anyString())).thenAnswer(llamada -> llamada.getArgument(0));
        when(baja.getInt("cantidad")).thenReturn(3);
        simularConsulta("fn_reporte_bajas", baja);

        reporteService.reporteBajas(DESDE, HASTA);

        verify(pdfService).generarReporte(anyString(), anyList(), filas.capture());
        assertEquals(
                List.of("01/12/2026 09:30", "codigo_barras", "nombre_producto", "3", "motivo", "usuario"),
                filas.getValue().getFirst());
    }

    @Test
    void obtenerInventario_variosProductos_sumaElValorYCuentaLosBajos() throws SQLException {
        simularConsulta("vw_inventario", producto("10.50", true), producto("4.00", false));
        when(jdbcTemplate.queryForObject(contains("fn_reporte_bajas"), eq(Integer.class), any(), any())).thenReturn(2);

        ReporteInventarioDTO inventario = reporteService.obtenerInventario();

        assertEquals(new BigDecimal("14.50"), inventario.getValorTotal());
        assertEquals(1, inventario.getProductosStockBajo());
        assertEquals(2, inventario.getBajasDelMes());
    }

    @Test
    void reporteInventario_conProductos_terminaConElResumen() throws SQLException {
        simularConsulta("vw_inventario", producto("10.50", true));
        when(jdbcTemplate.queryForObject(contains("fn_reporte_bajas"), eq(Integer.class), any(), any())).thenReturn(2);

        reporteService.reporteInventario();

        verify(pdfService).generarReporte(anyString(), anyList(), filas.capture());
        assertEquals("Bajo", filas.getValue().getFirst().get(4));
        assertTrue(filas.getValue().stream().anyMatch(fila -> fila.contains("Valor total") && fila.contains("$10,50")));
    }

    @SuppressWarnings("unchecked")
    private void simularConsulta(String origen, ResultSet... resultados) {
        // Sirve para las consultas con y sin parámetros.
        lenient().when(jdbcTemplate.query(contains(origen), any(RowMapper.class), any(Object[].class)))
                .thenAnswer(llamada -> leer(llamada.getArgument(1), resultados));
        lenient().when(jdbcTemplate.query(contains(origen), any(RowMapper.class)))
                .thenAnswer(llamada -> leer(llamada.getArgument(1), resultados));
    }

    private static List<Object> leer(RowMapper<Object> lector, ResultSet... resultados) throws SQLException {
        List<Object> filas = new ArrayList<>();
        for (ResultSet resultado : resultados) {
            filas.add(lector.mapRow(resultado, filas.size()));
        }
        return filas;
    }

    private static ResultSet producto(String valor, boolean stockBajo) throws SQLException {
        ResultSet fila = mock(ResultSet.class);
        when(fila.getString(anyString())).thenReturn("texto");
        when(fila.getBigDecimal("costo")).thenReturn(BigDecimal.ONE);
        when(fila.getBigDecimal("valor_inventario")).thenReturn(new BigDecimal(valor));
        when(fila.getBoolean("stock_bajo")).thenReturn(stockBajo);
        return fila;
    }
}
