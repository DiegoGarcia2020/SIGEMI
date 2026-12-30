using SIGEMI.Entidades.DTO;

namespace SIGEMI.Entidades;

/// <summary>Producto del catálogo, con su stock y su costo vigentes.</summary>
public class Producto
{
    public int IdProducto { get; set; }
    public string CodigoBarras { get; set; } = "";
    public string NombreProducto { get; set; } = "";
    public decimal Costo { get; set; }
    public decimal PrecioVenta { get; set; }
    public int Stock { get; set; }
    public int StockMinimo { get; set; }
    public int? UnidadesPorPaquete { get; set; }
    public bool Activo { get; set; } = true;
    public Categoria Categoria { get; set; } = new();
    public Producto? ProductoPaquete { get; set; }

    public bool TieneStockBajo() => Stock <= StockMinimo;

    /// <summary>Datos del aviso si el producto quedó en su mínimo o menos; si no, una lista vacía (RF-14).</summary>
    public List<StockBajoDTO> AvisarStockBajo(int stock) => stock > StockMinimo ? [] :
    [
        new StockBajoDTO
        {
            IdProducto = IdProducto,
            NombreProducto = NombreProducto,
            Stock = stock,
            StockMinimo = StockMinimo
        }
    ];

    public bool EsSuelto() => ProductoPaquete is not null;

    /// <summary>Rechaza la operación si el producto está inactivo o no alcanza el stock (RN-03).</summary>
    public void ExigirStock(int cantidad)
    {
        if (!Activo)
        {
            throw new ReglaNegocioException($"El producto {NombreProducto} está desactivado.");
        }
        if (cantidad > Stock)
        {
            string unidades = Stock == 1 ? "1 unidad" : $"{Stock} unidades";
            throw new ReglaNegocioException($"Solo hay {unidades} de {NombreProducto}.");
        }
    }
}
