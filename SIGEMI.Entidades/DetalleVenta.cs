namespace SIGEMI.Entidades;

/// <summary>Línea de una venta, con el precio y el costo de ese momento.</summary>
public class DetalleVenta
{
    public int IdDetalleVenta { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal CostoUnitario { get; set; }
    public Venta Venta { get; set; } = null!;
    public Producto Producto { get; set; } = new();

    public decimal ObtenerSubtotal() => Cantidad * PrecioUnitario;
}
