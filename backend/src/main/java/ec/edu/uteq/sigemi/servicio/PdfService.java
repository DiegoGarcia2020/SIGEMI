package ec.edu.uteq.sigemi.servicio;

import ec.edu.uteq.sigemi.dto.CierreCajaDTO;
import java.io.ByteArrayOutputStream;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;
import java.util.regex.Pattern;
import org.openpdf.text.Document;
import org.openpdf.text.Element;
import org.openpdf.text.Font;
import org.openpdf.text.FontFactory;
import org.openpdf.text.HeaderFooter;
import org.openpdf.text.PageSize;
import org.openpdf.text.Paragraph;
import org.openpdf.text.Phrase;
import org.openpdf.text.Rectangle;
import org.openpdf.text.pdf.PdfPCell;
import org.openpdf.text.pdf.PdfPTable;
import org.openpdf.text.pdf.PdfWriter;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

/** Documentos en PDF (VC-7 y AR-5). */
@Service
public class PdfService {

    private static final Font TITULO = FontFactory.getFont(FontFactory.HELVETICA_BOLD, 14);
    private static final Font NORMAL = FontFactory.getFont(FontFactory.HELVETICA, 10);
    private static final Font NEGRITA = FontFactory.getFont(FontFactory.HELVETICA_BOLD, 10);
    private static final Font PEQUENA = FontFactory.getFont(FontFactory.HELVETICA, 8);
    private static final Font PEQUENA_NEGRITA = FontFactory.getFont(FontFactory.HELVETICA_BOLD, 8);
    private static final float MARGEN = 36;
    private static final float ESPACIO = 12;
    private static final float RELLENO = 4;
    /** Compensa el relleno de la celda, para que un código de barras no se parta en dos líneas. */
    private static final int HOLGURA = 4;
    private static final int ANCHO_MINIMO = 8;
    private static final int ANCHO_MAXIMO = 34;

    /** Montos y cantidades, que van a la derecha. Un código de barras es más largo. */
    private static final Pattern NUMERO = Pattern.compile("-?\\$[\\d.,]+|-?\\d{1,6}");

    private final String nombreLocal;

    public PdfService(@Value("${sigemi.local.nombre}") String nombreLocal) {
        this.nombreLocal = nombreLocal;
    }

    /** Comprobante del cierre de caja (RF-23). */
    public byte[] generarComprobanteCierre(CierreCajaDTO cierre) {
        PdfPTable tabla = new PdfPTable(2);
        tabla.setWidthPercentage(100);
        tabla.setSpacingBefore(ESPACIO);
        agregarFila(tabla, "Caja", String.valueOf(cierre.getIdCaja()), NORMAL);
        agregarFila(tabla, "Apertura", cierre.getFechaApertura().format(Formato.FECHA_HORA), NORMAL);
        agregarFila(tabla, "Cierre", cierre.getFechaCierre().format(Formato.FECHA_HORA), NORMAL);
        agregarFila(tabla, "Monto inicial", Formato.dinero(cierre.getMontoInicial()), NORMAL);
        agregarFila(tabla, "Ventas en efectivo", Formato.dinero(cierre.getVentasEfectivo()), NORMAL);
        agregarFila(tabla, "Efectivo esperado", Formato.dinero(cierre.getEfectivoEsperado()), NEGRITA);
        agregarFila(tabla, "Efectivo contado", Formato.dinero(cierre.getEfectivoContado()), NEGRITA);
        agregarFila(tabla, nombreDeLaDiferencia(cierre.getDiferencia()),
                Formato.dinero(cierre.getDiferencia().abs()), NEGRITA);
        agregarFila(tabla, "Ventas por transferencia", Formato.dinero(cierre.getVentasTransferencia()), NORMAL);

        ByteArrayOutputStream salida = new ByteArrayOutputStream();
        try (Document documento = new Document(PageSize.A5, MARGEN, MARGEN, MARGEN, MARGEN)) {
            PdfWriter.getInstance(documento, salida);
            documento.open();
            documento.add(centrado(nombreLocal, TITULO));
            documento.add(centrado("Comprobante de cierre de caja", NEGRITA));
            documento.add(tabla);
        }
        return salida.toByteArray();
    }

    /** Tabla con título y encabezado en cada página, para cualquier reporte (RF-25 a RF-27). */
    public byte[] generarReporte(String titulo, List<String> columnas, List<List<String>> filas) {
        ByteArrayOutputStream salida = new ByteArrayOutputStream();
        try (Document documento = new Document(PageSize.A4, MARGEN, MARGEN, MARGEN, MARGEN)) {
            PdfWriter.getInstance(documento, salida);
            HeaderFooter pie = new HeaderFooter(new Phrase("Página ", PEQUENA), true);
            pie.setAlignment(Element.ALIGN_CENTER);
            pie.setBorder(Rectangle.NO_BORDER);
            documento.setFooter(pie);
            documento.open();
            documento.add(centrado(nombreLocal, TITULO));
            documento.add(centrado(titulo, NEGRITA));
            documento.add(centrado("Generado el " + LocalDateTime.now().format(Formato.FECHA_HORA), PEQUENA));
            documento.add(filas.isEmpty()
                    ? centrado("No hay datos para mostrar", NORMAL)
                    : crearTabla(columnas, filas));
        }
        return salida.toByteArray();
    }

    private static PdfPTable crearTabla(List<String> columnas, List<List<String>> filas) {
        PdfPTable tabla = new PdfPTable(calcularAnchos(columnas, filas));
        tabla.setWidthPercentage(100);
        tabla.setSpacingBefore(ESPACIO);
        tabla.setHeaderRows(1);
        for (int i = 0; i < columnas.size(); i++) {
            // El encabezado se alinea como los datos de su columna.
            tabla.addCell(crearCelda(columnas.get(i), PEQUENA_NEGRITA, esNumero(filas.getFirst().get(i))));
        }
        for (List<String> fila : filas) {
            for (String valor : fila) {
                tabla.addCell(crearCelda(valor, PEQUENA, esNumero(valor)));
            }
        }
        return tabla;
    }

    /** Cada columna ocupa según su texto más largo, dentro de unos límites. */
    private static float[] calcularAnchos(List<String> columnas, List<List<String>> filas) {
        float[] anchos = new float[columnas.size()];
        for (int i = 0; i < anchos.length; i++) {
            int columna = i;
            int masLargo = filas.stream().mapToInt(fila -> fila.get(columna).length()).max().orElse(0);
            int necesario = Math.max(masLargo, columnas.get(i).length()) + HOLGURA;
            anchos[i] = Math.clamp(necesario, ANCHO_MINIMO, ANCHO_MAXIMO);
        }
        return anchos;
    }

    private static boolean esNumero(String texto) {
        return NUMERO.matcher(texto).matches();
    }

    private static PdfPCell crearCelda(String texto, Font fuente, boolean aLaDerecha) {
        PdfPCell celda = new PdfPCell(new Phrase(texto, fuente));
        celda.setBorder(Rectangle.BOTTOM);
        celda.setPadding(RELLENO);
        if (aLaDerecha) {
            celda.setHorizontalAlignment(Element.ALIGN_RIGHT);
        }
        return celda;
    }

    private static String nombreDeLaDiferencia(BigDecimal diferencia) {
        return switch (diferencia.signum()) {
            case -1 -> "Faltante";
            case 1 -> "Sobrante";
            default -> "Diferencia";
        };
    }

    private static Paragraph centrado(String texto, Font fuente) {
        Paragraph parrafo = new Paragraph(texto, fuente);
        parrafo.setAlignment(Element.ALIGN_CENTER);
        return parrafo;
    }

    private static void agregarFila(PdfPTable tabla, String nombre, String valor, Font fuente) {
        PdfPCell celdaNombre = new PdfPCell(new Phrase(nombre, fuente));
        PdfPCell celdaValor = new PdfPCell(new Phrase(valor, fuente));
        celdaValor.setHorizontalAlignment(Element.ALIGN_RIGHT);
        for (PdfPCell celda : new PdfPCell[] {celdaNombre, celdaValor}) {
            celda.setBorder(Rectangle.BOTTOM);
            celda.setPadding(5);
            tabla.addCell(celda);
        }
    }
}
