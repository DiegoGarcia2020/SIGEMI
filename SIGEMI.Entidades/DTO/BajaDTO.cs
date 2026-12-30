namespace SIGEMI.Entidades.DTO;

/// <summary>Fila de las bajas (F14).</summary>
public class BajaDTO
{
    public DateTime FechaMovimiento { get; set; }
    public string NombreProducto { get; set; } = "";
    public int Cantidad { get; set; }
    public string Motivo { get; set; } = "";
    public string Usuario { get; set; } = "";
}
