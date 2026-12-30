namespace SIGEMI.Entidades.DTO;

/// <summary>Reporte de inventario completo.</summary>
public class ReporteInventarioDTO
{
    public decimal ValorTotal { get; set; }
    public List<LineaInventarioDTO> Lineas { get; set; } = [];
    public List<BajaDTO> Bajas { get; set; } = [];
}
