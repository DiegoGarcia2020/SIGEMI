using QuestPDF;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;

namespace SIGEMI.Negocio;

/// <summary>Comprobante de cierre y reportes en PDF con QuestPDF (RF-23, RF-25 a RF-27).</summary>
public class PdfService(Configuracion configuracion)
{
    private const string Verde = "#0F5B3E";

    private readonly Configuracion _configuracion = configuracion;

    // Licencia gratuita para negocios pequeños e instituciones académicas (A5, tabla 9)
    static PdfService() => Settings.License = LicenseType.Community;

    /// <summary>Comprobante del cierre de caja (RF-23).</summary>
    public byte[] GenerarComprobanteCierre(CierreCajaDTO cierre)
    {
        string resultado = cierre.Diferencia switch
        {
            < 0m => $"Falta {-cierre.Diferencia:C2}",
            > 0m => $"Sobra {cierre.Diferencia:C2}",
            _ => "Sin diferencia"
        };
        List<string[]> filas =
        [
            ["Apertura", $"{cierre.FechaApertura:dd/MM/yyyy HH:mm}"],
            ["Cierre", $"{cierre.FechaCierre:dd/MM/yyyy HH:mm}"],
            ["Monto inicial", $"{cierre.MontoInicial:C2}"],
            ["Ventas en efectivo", $"{cierre.EfectivoEsperado - cierre.MontoInicial:C2}"],
            ["Ventas por transferencia", $"{cierre.VentasTransferencia:C2}"],
            ["Efectivo esperado", $"{cierre.EfectivoEsperado:C2}"],
            ["Efectivo contado", $"{cierre.EfectivoContado:C2}"],
            ["Resultado", resultado]
        ];
        return GenerarReporte($"Cierre de caja N.º {cierre.IdCaja}", ["Concepto", "Valor"], filas);
    }

    /// <summary>Inventario valorizado y, en otra tabla, las bajas del mes (RF-27).</summary>
    public byte[] GenerarInventario(ReporteInventarioDTO inventario)
    {
        List<string[]> productos = [.. inventario.Lineas.Select(l => new[]
        {
            l.NombreProducto, l.NombreCategoria,
            !l.Activo ? $"{l.Stock} (desactivado)" : l.StockBajo ? $"{l.Stock} (bajo)" : $"{l.Stock}",
            $"{l.Costo:C2}", $"{l.ValorInventario:C2}"
        })];
        productos.Add(["TOTAL", "", "", "", $"{inventario.ValorTotal:C2}"]);
        List<string[]> bajas = [.. inventario.Bajas.Select(b => new[]
        {
            b.NombreProducto, b.Motivo, $"{b.Cantidad}", $"{b.FechaMovimiento:dd/MM/yyyy}", b.Usuario
        })];
        return Generar($"Inventario al {DateTime.Now:dd/MM/yyyy HH:mm}", columna =>
        {
            columna.Item().Table(tabla =>
                LlenarTabla(tabla, ["Producto", "Categoría", "Stock", "Costo", "Valor"], productos));
            columna.Item().PaddingTop(16).PaddingBottom(6).Text("Bajas del mes").FontSize(13);
            if (bajas.Count == 0)
            {
                columna.Item().Text("No hubo bajas este mes.");
                return;
            }
            columna.Item().Table(tabla =>
                LlenarTabla(tabla, ["Producto", "Motivo", "Cantidad", "Fecha", "Usuario"], bajas));
        });
    }

    /// <summary>Tabla con título. La primera columna es más ancha y el encabezado se repite en cada página.</summary>
    public byte[] GenerarReporte(string titulo, string[] columnas, List<string[]> filas) =>
        Generar(titulo, columna => columna.Item().Table(tabla => LlenarTabla(tabla, columnas, filas)));

    private byte[] Generar(string titulo, Action<ColumnDescriptor> contenido) =>
        Document.Create(documento => documento.Page(pagina =>
        {
            pagina.Size(PageSizes.A4);
            pagina.Margin(40);
            pagina.DefaultTextStyle(estilo => estilo.FontSize(10));
            pagina.Header().PaddingBottom(12).Column(columna =>
            {
                columna.Item().Text(_configuracion.NombreLocal).FontSize(16).Bold().FontColor(Verde);
                columna.Item().Text(titulo).FontSize(13);
            });
            pagina.Content().Column(contenido);
            pagina.Footer().AlignCenter().Text(texto =>
            {
                texto.Span("Documento no tributario · Página ");
                texto.CurrentPageNumber();
                texto.Span(" de ");
                texto.TotalPages();
            });
        })).GeneratePdf();

    private static void LlenarTabla(TableDescriptor tabla, string[] columnas, List<string[]> filas)
    {
        tabla.ColumnsDefinition(definicion =>
        {
            for (int i = 0; i < columnas.Length; i++)
            {
                definicion.RelativeColumn(i <= 1 ? 2 : 1.3f);
            }
        });
        tabla.Header(encabezado =>
        {
            foreach (string columna in columnas)
            {
                encabezado.Cell().Background(Verde).Padding(5).Text(columna).Bold().FontColor(Colors.White);
            }
        });
        foreach (string[] fila in filas)
        {
            foreach (string valor in fila)
            {
                tabla.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).Padding(5).Text(valor);
            }
        }
    }
}
