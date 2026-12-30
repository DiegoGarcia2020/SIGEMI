namespace SIGEMI.Entidades.DTO;

/// <summary>Venta armada en la pantalla, lista para confirmar.</summary>
public class DatosVentaDTO
{
    public FormaPago FormaPago { get; set; }
    public decimal? MontoRecibido { get; set; }
    public string? ReferenciaTransferencia { get; set; }
    public bool TransferenciaConfirmada { get; set; }
    public List<LineaVentaDTO> Lineas { get; set; } = [];
}
