namespace SIGEMI.Entidades.DTO;

/// <summary>Resultado del cierre y datos del comprobante.</summary>
public class CierreCajaDTO
{
    public int IdCaja { get; set; }
    public DateTime FechaApertura { get; set; }
    public DateTime FechaCierre { get; set; }
    public decimal MontoInicial { get; set; }
    public decimal VentasTransferencia { get; set; }
    public decimal EfectivoEsperado { get; set; }
    public decimal EfectivoContado { get; set; }
    public decimal Diferencia { get; set; }
    public string? AvisoRespaldo { get; set; }
}
