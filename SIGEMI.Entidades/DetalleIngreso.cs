namespace SIGEMI.Entidades;

/// <summary>Línea de una factura de compra.</summary>
public class DetalleIngreso
{
    public int IdDetalleIngreso { get; set; }
    public int Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal CostoAnterior { get; set; }
    public Ingreso Ingreso { get; set; } = null!;
    public Producto Producto { get; set; } = new();
}
