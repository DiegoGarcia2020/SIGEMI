namespace SIGEMI.Entidades.DTO;

/// <summary>Fila del inventario (V02).</summary>
public class LineaInventarioDTO
{
    public string CodigoBarras { get; set; } = "";
    public string NombreProducto { get; set; } = "";
    public string NombreCategoria { get; set; } = "";
    public int Stock { get; set; }
    public int StockMinimo { get; set; }
    public decimal Costo { get; set; }
    public decimal ValorInventario { get; set; }
    public bool StockBajo { get; set; }
    public bool Activo { get; set; } = true;
}
