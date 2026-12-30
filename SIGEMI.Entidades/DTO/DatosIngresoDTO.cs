namespace SIGEMI.Entidades.DTO;

/// <summary>Factura escrita en la pantalla.</summary>
public class DatosIngresoDTO
{
    public int IdProveedor { get; set; }
    public string NumeroFactura { get; set; } = "";
    public DateOnly FechaFactura { get; set; }
    public decimal TotalIngreso { get; set; }
    public List<LineaIngresoDTO> Lineas { get; set; } = [];
}
