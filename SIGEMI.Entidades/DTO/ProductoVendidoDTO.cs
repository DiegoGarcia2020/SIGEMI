namespace SIGEMI.Entidades.DTO;

/// <summary>Fila de los más vendidos (F13).</summary>
public class ProductoVendidoDTO
{
    public string CodigoBarras { get; set; } = "";
    public string NombreProducto { get; set; } = "";
    public int UnidadesVendidas { get; set; }
    public decimal TotalVendido { get; set; }
    public decimal Ganancia { get; set; }
}
