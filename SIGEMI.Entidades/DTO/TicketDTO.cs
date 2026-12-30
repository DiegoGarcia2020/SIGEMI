namespace SIGEMI.Entidades.DTO;

/// <summary>Ticket que se muestra en pantalla.</summary>
public class TicketDTO
{
    public string NombreLocal { get; set; } = "";
    public int IdVenta { get; set; }
    public DateTime FechaVenta { get; set; }
    public string Cajero { get; set; } = "";
    public FormaPago FormaPago { get; set; }
    public decimal TotalVenta { get; set; }
    public decimal? MontoRecibido { get; set; }
    public decimal Cambio { get; set; }
    public List<LineaTicketDTO> Lineas { get; set; } = [];

    /// <summary>Productos que la venta dejó en su mínimo o menos (RF-14). No sale en el ticket.</summary>
    public List<StockBajoDTO> StockBajo { get; set; } = [];
}
