namespace SIGEMI.Entidades.DTO;

/// <summary>Producto, cantidad y costo de una factura.</summary>
public class LineaIngresoDTO
{
    public int IdProducto { get; set; }
    public int Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
}
