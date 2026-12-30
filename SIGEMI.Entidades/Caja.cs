namespace SIGEMI.Entidades;

/// <summary>Caja diaria, desde que se abre hasta que se cierra.</summary>
public class Caja
{
    public int IdCaja { get; set; }
    public DateTime FechaApertura { get; set; }
    public decimal MontoInicial { get; set; }
    public EstadoCaja EstadoCaja { get; set; }
    public DateTime? FechaCierre { get; set; }
    public decimal? EfectivoEsperado { get; set; }
    public decimal? EfectivoContado { get; set; }
    public Usuario UsuarioApertura { get; set; } = new();
    public Usuario? UsuarioCierre { get; set; }

    public bool EsDeUnDiaAnterior() => FechaApertura.Date < DateTime.Today;
}
