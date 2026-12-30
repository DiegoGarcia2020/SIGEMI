namespace SIGEMI.Entidades.DTO;

/// <summary>Panel del día (F11).</summary>
public class PanelDTO
{
    public int NumeroVentas { get; set; }
    public decimal TotalVendido { get; set; }
    public decimal TotalEfectivo { get; set; }
    public decimal TotalTransferencia { get; set; }
    public decimal Ganancia { get; set; }
    public int ProductosVendidos { get; set; }
    public int ProductosStockBajo { get; set; }
    public int SolicitudesPendientes { get; set; }
}
