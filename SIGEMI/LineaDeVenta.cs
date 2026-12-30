using SIGEMI.Entidades.DTO;

namespace SIGEMI;

/// <summary>Línea de la venta mientras está en la pantalla. El total definitivo lo calcula VentaService.</summary>
internal class LineaDeVenta(ProductoCajaDTO producto)
{
    public ProductoCajaDTO Producto { get; } = producto;
    public int Cantidad { get; set; }
    public decimal Subtotal => Cantidad * Producto.PrecioVenta;
}
