package ec.edu.uteq.sigemi.servicio;

import static org.junit.jupiter.api.Assertions.assertTrue;

import ec.edu.uteq.sigemi.dto.CierreCajaDTO;
import java.io.IOException;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Collections;
import java.util.List;
import org.junit.jupiter.api.Test;
import org.openpdf.text.pdf.PdfReader;
import org.openpdf.text.pdf.parser.PdfTextExtractor;

class PdfServiceTest {

    private final PdfService pdfService = new PdfService("Minimarket Ñandú");

    @Test
    void generarComprobanteCierre_conFaltante_loMuestraConFormatoDeEcuador() throws IOException {
        String texto = textoDelComprobante("-1.00");

        assertTrue(texto.contains("Minimarket Ñandú"), texto);
        assertTrue(texto.contains("25/12/2026 20:00"), texto);
        assertTrue(texto.contains("$1.155,50"), texto);
        assertTrue(texto.contains("Faltante"), texto);
        assertTrue(texto.contains("$1,00"), texto);
    }

    @Test
    void generarComprobanteCierre_sobraONoHayDiferencia_cambiaElNombre() throws IOException {
        assertTrue(textoDelComprobante("2.00").contains("Sobrante"));
        assertTrue(textoDelComprobante("0.00").contains("Diferencia"));
    }

    @Test
    void generarReporte_muchasFilas_repiteElEncabezadoEnCadaPagina() throws IOException {
        List<List<String>> filas = Collections.nCopies(120, List.of("Agua", "$1,00"));

        byte[] pdf = pdfService.generarReporte("Reporte de prueba", List.of("Producto", "Precio"), filas);

        try (PdfReader lector = new PdfReader(pdf)) {
            assertTrue(lector.getNumberOfPages() > 1);
            for (int pagina = 1; pagina <= lector.getNumberOfPages(); pagina++) {
                assertTrue(new PdfTextExtractor(lector).getTextFromPage(pagina).contains("Producto"));
            }
        }
    }

    @Test
    void generarReporte_inventarioConDatosLargos_noParteElCodigoDeBarras() throws IOException {
        byte[] pdf = pdfService.generarReporte("Inventario",
                List.of("Código", "Producto", "Categoría", "Stock", "Aviso", "Costo", "Valor"),
                List.of(List.of("2800000000427", "Caramelos surtidos, paquete de 50 unidades", "Golosinas y confitería",
                        "10000", "Bajo", "$1.234,50", "$445.611,17")));

        try (PdfReader lector = new PdfReader(pdf)) {
            assertTrue(new PdfTextExtractor(lector).getTextFromPage(1).contains("2800000000427"));
        }
    }

    @Test
    void generarReporte_sinFilas_loDice() throws IOException {
        byte[] pdf = pdfService.generarReporte("Reporte de prueba", List.of("Producto"), List.of());

        try (PdfReader lector = new PdfReader(pdf)) {
            assertTrue(new PdfTextExtractor(lector).getTextFromPage(1).contains("No hay datos para mostrar"));
        }
    }

    private String textoDelComprobante(String diferencia) throws IOException {
        LocalDateTime cierre = LocalDateTime.of(2026, 12, 25, 20, 0);
        BigDecimal esperado = new BigDecimal("1155.50");
        byte[] pdf = pdfService.generarComprobanteCierre(new CierreCajaDTO(
                4, cierre.minusHours(12), cierre, new BigDecimal("20.00"), new BigDecimal("1135.50"),
                new BigDecimal("8.00"), esperado, esperado.add(new BigDecimal(diferencia)), new BigDecimal(diferencia)));
        try (PdfReader lector = new PdfReader(pdf)) {
            return new PdfTextExtractor(lector).getTextFromPage(1);
        }
    }
}
