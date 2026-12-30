namespace SIGEMI.Entidades.DTO;

/// <summary>Fila del reporte de ventas (F12).</summary>
public class VentasDelDiaDTO
{
    public DateOnly Fecha { get; set; }
    public int NumeroVentas { get; set; }
    public decimal TotalEfectivo { get; set; }
    public decimal TotalTransferencia { get; set; }
    public decimal TotalVendido { get; set; }
    public decimal Ganancia { get; set; }
}
