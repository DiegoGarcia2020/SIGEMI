namespace SIGEMI.Entidades.DTO;

/// <summary>Caja abierta con su efectivo acumulado.</summary>
public class CajaAbiertaDTO
{
    public int IdCaja { get; set; }
    public DateTime FechaApertura { get; set; }
    public decimal MontoInicial { get; set; }
    public decimal EfectivoAcumulado { get; set; }
    public bool DeUnDiaAnterior { get; set; }
}
