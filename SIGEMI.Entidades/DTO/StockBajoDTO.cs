namespace SIGEMI.Entidades.DTO;

/// <summary>Producto con stock igual o menor al mínimo.</summary>
public class StockBajoDTO
{
    public int IdProducto { get; set; }
    public string NombreProducto { get; set; } = "";
    public int Stock { get; set; }
    public int StockMinimo { get; set; }

    /// <summary>Aviso corto para la pantalla; vacío si ningún producto quedó en su mínimo (RF-14).</summary>
    public static string Describir(List<StockBajoDTO> productos) => productos.Count == 0 ? ""
        : $"Stock bajo: {string.Join(", ", productos.Take(2).Select(p => $"{p.NombreProducto} ({p.Stock})"))}"
            + (productos.Count > 2 ? $" y {productos.Count - 2} más" : "") + ".";
}
