namespace SIGEMI.Entidades.DTO;

/// <summary>Línea del ticket.</summary>
public class LineaTicketDTO
{
    public string NombreProducto { get; set; } = "";
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}
