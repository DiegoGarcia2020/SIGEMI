package ec.edu.uteq.sigemi.servicio;

import ec.edu.uteq.sigemi.dto.LineaInventarioDTO;
import ec.edu.uteq.sigemi.dto.PanelDTO;
import ec.edu.uteq.sigemi.dto.ReporteInventarioDTO;
import java.math.BigDecimal;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.function.Function;
import java.util.function.ToIntFunction;
import lombok.RequiredArgsConstructor;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

/** Panel del día y reportes (AR-4 y AR-5). Los cálculos los hacen las funciones y vistas del A9. */
@Service
@RequiredArgsConstructor
@Transactional(readOnly = true)
public class ReporteService {

    private static final int LIMITE_MAS_VENDIDOS = 10;

    private final JdbcTemplate jdbcTemplate;
    private final PdfService pdfService;

    /** Ventas, ganancia y avisos de un día (RF-24; A9, F11). */
    public PanelDTO obtenerPanelDelDia(LocalDate fecha) {
        Integer productosVendidos = jdbcTemplate.queryForObject("""
                SELECT COALESCE(SUM(d.cantidad), 0)
                  FROM detalle_venta d
                  JOIN venta v ON v.id_venta = d.id_venta
                 WHERE v.estado_venta = 'CONFIRMADA'
                   AND v.fecha_venta >= ?
                   AND v.fecha_venta < ?
                """, Integer.class, fecha, fecha.plusDays(1));
        return jdbcTemplate.queryForObject("SELECT * FROM fn_panel_del_dia(?)", (fila, numero) -> new PanelDTO(
                fila.getInt("numero_ventas"),
                fila.getBigDecimal("total_vendido"),
                fila.getBigDecimal("total_efectivo"),
                fila.getBigDecimal("total_transferencia"),
                fila.getBigDecimal("ganancia"),
                productosVendidos,
                fila.getInt("productos_stock_bajo"),
                fila.getInt("solicitudes_pendientes")), fecha);
    }

    /** Ventas y ganancia de cada día de un período, en PDF (RF-25; A9, F12). */
    public byte[] reporteVentas(LocalDate desde, LocalDate hasta) {
        exigirPeriodoValido(desde, hasta);
        List<VentasDelDia> dias = jdbcTemplate.query(
                "SELECT * FROM fn_reporte_ventas(?, ?)", ReporteService::leerVentasDelDia, desde, hasta);

        List<List<String>> filas = new ArrayList<>();
        dias.forEach(dia -> filas.add(List.of(
                dia.fecha().format(Formato.FECHA),
                String.valueOf(dia.numeroVentas()),
                Formato.dinero(dia.efectivo()),
                Formato.dinero(dia.transferencia()),
                Formato.dinero(dia.total()),
                Formato.dinero(dia.ganancia()))));
        if (!dias.isEmpty()) {
            filas.add(List.of(
                    "Total",
                    String.valueOf(sumarEnteros(dias, VentasDelDia::numeroVentas)),
                    Formato.dinero(sumar(dias, VentasDelDia::efectivo)),
                    Formato.dinero(sumar(dias, VentasDelDia::transferencia)),
                    Formato.dinero(sumar(dias, VentasDelDia::total)),
                    Formato.dinero(sumar(dias, VentasDelDia::ganancia))));
        }
        return pdfService.generarReporte(titular("Ventas y ganancia", desde, hasta),
                List.of("Fecha", "Ventas", "Efectivo", "Transferencia", "Total vendido", "Ganancia"), filas);
    }

    /** Los diez productos con más unidades vendidas en un período, en PDF (RF-26; A9, F13). */
    public byte[] reporteMasVendidos(LocalDate desde, LocalDate hasta) {
        exigirPeriodoValido(desde, hasta);
        List<List<String>> filas = jdbcTemplate.query("SELECT * FROM fn_productos_mas_vendidos(?, ?, ?)",
                (fila, numero) -> List.of(
                        String.valueOf(numero + 1),
                        fila.getString("codigo_barras"),
                        fila.getString("nombre_producto"),
                        String.valueOf(fila.getInt("unidades_vendidas")),
                        Formato.dinero(fila.getBigDecimal("total_vendido")),
                        Formato.dinero(fila.getBigDecimal("ganancia"))),
                desde, hasta, LIMITE_MAS_VENDIDOS);
        return pdfService.generarReporte(titular("Productos más vendidos", desde, hasta),
                List.of("N.º", "Código", "Producto", "Unidades", "Total vendido", "Ganancia"), filas);
    }

    /** Stock, costo y valor de los productos activos, con el resumen del mes (RF-27; A9, V02 y F14). */
    public ReporteInventarioDTO obtenerInventario() {
        List<LineaInventarioDTO> lineas = jdbcTemplate.query(
                "SELECT * FROM vw_inventario ORDER BY nombre_categoria, nombre_producto",
                (fila, numero) -> new LineaInventarioDTO(
                        fila.getString("codigo_barras"),
                        fila.getString("nombre_producto"),
                        fila.getString("nombre_categoria"),
                        fila.getInt("stock"),
                        fila.getInt("stock_minimo"),
                        fila.getBigDecimal("costo"),
                        fila.getBigDecimal("valor_inventario"),
                        fila.getBoolean("stock_bajo")));
        LocalDateTime ahora = LocalDateTime.now();
        Integer bajasDelMes = jdbcTemplate.queryForObject("SELECT COUNT(*) FROM fn_reporte_bajas(?, ?)",
                Integer.class, ahora.toLocalDate().withDayOfMonth(1), ahora.toLocalDate());
        return new ReporteInventarioDTO(
                ahora,
                sumar(lineas, LineaInventarioDTO::getValorInventario),
                (int) lineas.stream().filter(LineaInventarioDTO::isStockBajo).count(),
                bajasDelMes,
                lineas);
    }

    /** El mismo inventario de {@link #obtenerInventario()}, en PDF (RF-27). */
    public byte[] reporteInventario() {
        ReporteInventarioDTO inventario = obtenerInventario();
        List<List<String>> filas = new ArrayList<>();
        inventario.getLineas().forEach(linea -> filas.add(List.of(
                linea.getCodigoBarras(),
                linea.getNombreProducto(),
                linea.getCategoria(),
                String.valueOf(linea.getStock()),
                linea.isStockBajo() ? "Bajo" : "",
                Formato.dinero(linea.getCosto()),
                Formato.dinero(linea.getValorInventario()))));
        filas.add(List.of("", "Valor total", "", "", "", "", Formato.dinero(inventario.getValorTotal())));
        filas.add(List.of("", "Productos con stock bajo", "", "", "", "",
                String.valueOf(inventario.getProductosStockBajo())));
        filas.add(List.of("", "Bajas registradas este mes", "", "", "", "",
                String.valueOf(inventario.getBajasDelMes())));
        return pdfService.generarReporte(
                "Inventario al " + inventario.getFechaCorte().format(Formato.FECHA_HORA),
                List.of("Código", "Producto", "Categoría", "Stock", "Aviso", "Costo", "Valor"), filas);
    }

    /** Productos dañados o vencidos que se retiraron en un período, en PDF (RF-12; A9, F14). */
    public byte[] reporteBajas(LocalDate desde, LocalDate hasta) {
        exigirPeriodoValido(desde, hasta);
        List<List<String>> filas = jdbcTemplate.query("SELECT * FROM fn_reporte_bajas(?, ?)",
                (fila, numero) -> List.of(
                        fila.getObject("fecha_movimiento", LocalDateTime.class).format(Formato.FECHA_HORA),
                        fila.getString("codigo_barras"),
                        fila.getString("nombre_producto"),
                        String.valueOf(fila.getInt("cantidad")),
                        fila.getString("motivo"),
                        fila.getString("usuario")),
                desde, hasta);
        return pdfService.generarReporte(titular("Bajas de inventario", desde, hasta),
                List.of("Fecha", "Código", "Producto", "Cantidad", "Motivo", "Usuario"), filas);
    }

    /** También lo revisa la pantalla, pero a la API se la puede llamar sin ella (A11, C11). */
    private static void exigirPeriodoValido(LocalDate desde, LocalDate hasta) {
        if (desde.isAfter(hasta)) {
            throw new DatosNoValidosException("La fecha inicial no puede ser posterior a la final");
        }
    }

    private static String titular(String nombre, LocalDate desde, LocalDate hasta) {
        return "%s del %s al %s".formatted(nombre, desde.format(Formato.FECHA), hasta.format(Formato.FECHA));
    }

    private static VentasDelDia leerVentasDelDia(ResultSet fila, int numero) throws SQLException {
        return new VentasDelDia(
                fila.getObject("fecha", LocalDate.class),
                fila.getInt("numero_ventas"),
                fila.getBigDecimal("total_efectivo"),
                fila.getBigDecimal("total_transferencia"),
                fila.getBigDecimal("total_vendido"),
                fila.getBigDecimal("ganancia"));
    }

    private static <T> BigDecimal sumar(List<T> filas, Function<T, BigDecimal> campo) {
        return filas.stream().map(campo).reduce(BigDecimal.ZERO, BigDecimal::add);
    }

    private static <T> int sumarEnteros(List<T> filas, ToIntFunction<T> campo) {
        return filas.stream().mapToInt(campo).sum();
    }

    /** Fila de la función F12 del A9. */
    private record VentasDelDia(
            LocalDate fecha,
            int numeroVentas,
            BigDecimal efectivo,
            BigDecimal transferencia,
            BigDecimal total,
            BigDecimal ganancia) {
    }
}
