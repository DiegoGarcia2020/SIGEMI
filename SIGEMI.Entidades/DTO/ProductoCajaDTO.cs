namespace SIGEMI.Entidades.DTO;

/// <summary>Producto para vender o consultar, sin el costo.</summary>
public class ProductoCajaDTO
{
    public int IdProducto { get; set; }
    public string CodigoBarras { get; set; } = "";
    public string NombreProducto { get; set; } = "";
    public decimal PrecioVenta { get; set; }
    public int Stock { get; set; }
    public bool StockBajo { get; set; }
    public int? IdProductoPaquete { get; set; }
    public int? UnidadesPorPaquete { get; set; }
    public int? StockPaquete { get; set; }
}
