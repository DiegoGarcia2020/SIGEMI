namespace SIGEMI.Entidades;

/// <summary>Producto que pidieron los clientes y no había.</summary>
public class ProductoSolicitado
{
    public int IdSolicitud { get; set; }
    public string DescripcionProducto { get; set; } = "";
    public int NumeroSolicitudes { get; set; }
    public EstadoSolicitud EstadoSolicitud { get; set; }
    public DateTime FechaPrimeraSolicitud { get; set; }
    public DateTime FechaUltimaSolicitud { get; set; }
    public Producto? Producto { get; set; }
    public Usuario Usuario { get; set; } = new();
}
