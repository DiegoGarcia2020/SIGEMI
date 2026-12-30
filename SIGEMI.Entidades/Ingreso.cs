namespace SIGEMI.Entidades;

/// <summary>Factura de compra registrada.</summary>
public class Ingreso
{
    public int IdIngreso { get; set; }
    public string NumeroFactura { get; set; } = "";
    public DateOnly FechaFactura { get; set; }
    public DateTime FechaRegistro { get; set; }
    public decimal TotalIngreso { get; set; }
    public EstadoIngreso EstadoIngreso { get; set; }
    public string? MotivoAnulacion { get; set; }
    public DateTime? FechaAnulacion { get; set; }
    public Proveedor Proveedor { get; set; } = new();
    public Usuario UsuarioRegistro { get; set; } = new();
    public List<DetalleIngreso> Detalles { get; } = [];

    public void AgregarDetalle(DetalleIngreso detalle)
    {
        detalle.Ingreso = this;
        Detalles.Add(detalle);
    }
}
