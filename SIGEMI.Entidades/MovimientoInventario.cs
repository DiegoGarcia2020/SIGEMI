namespace SIGEMI.Entidades;

/// <summary>Cambio de stock que no es una venta ni un ingreso.</summary>
public class MovimientoInventario
{
    public int IdMovimiento { get; set; }
    public TipoMovimiento TipoMovimiento { get; set; }
    public int Cantidad { get; set; }
    public int StockResultante { get; set; }
    public string? Motivo { get; set; }
    public DateTime FechaMovimiento { get; set; }
    public Producto Producto { get; set; } = new();
    public Usuario Usuario { get; set; } = new();
}
