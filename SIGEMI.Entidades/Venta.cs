namespace SIGEMI.Entidades;

/// <summary>Venta confirmada o anulada.</summary>
public class Venta
{
    public int IdVenta { get; set; }
    public DateTime FechaVenta { get; set; }
    public decimal TotalVenta { get; set; }
    public FormaPago FormaPago { get; set; }
    public decimal? MontoRecibido { get; set; }
    public string? ReferenciaTransferencia { get; set; }
    public bool TransferenciaConfirmada { get; set; }
    public EstadoVenta EstadoVenta { get; set; }
    public string? MotivoAnulacion { get; set; }
    public DateTime? FechaAnulacion { get; set; }
    public Caja Caja { get; set; } = new();
    public Usuario UsuarioVenta { get; set; } = new();
    public Usuario? UsuarioAnulacion { get; set; }
    public List<DetalleVenta> Detalles { get; } = [];

    public void AgregarDetalle(DetalleVenta detalle)
    {
        detalle.Venta = this;
        Detalles.Add(detalle);
    }

    public decimal CalcularTotal() => Detalles.Sum(detalle => detalle.ObtenerSubtotal());

    /// <summary>Cambio que se entrega al cliente; 0 en una transferencia (RF-18).</summary>
    public decimal ObtenerCambio() => FormaPago == FormaPago.EFECTIVO ? (MontoRecibido ?? 0m) - TotalVenta : 0m;
}
