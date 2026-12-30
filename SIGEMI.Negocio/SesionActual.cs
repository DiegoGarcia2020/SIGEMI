using SIGEMI.Entidades;

namespace SIGEMI.Negocio;

/// <summary>Usuario conectado y comprobación de permisos (A5, DA-03 y DA-07). Hay una sola en el programa.</summary>
public class SesionActual
{
    private const int MinutosSinActividad = 30;

    public Usuario? Usuario { get; private set; }

    public DateTime UltimaActividad { get; set; }

    /// <summary>Guarda el usuario que inició sesión y la hora (RF-01).</summary>
    public void Iniciar(Usuario usuario)
    {
        Usuario = usuario;
        UltimaActividad = DateTime.Now;
    }

    /// <summary>Borra el usuario (RF-02).</summary>
    public void Cerrar() => Usuario = null;

    /// <summary>Anota que se usó el teclado o el ratón. Una sesión vencida ya no se renueva (RF-02).</summary>
    public void RegistrarActividad()
    {
        if (!HaVencido())
        {
            UltimaActividad = DateTime.Now;
        }
    }

    /// <summary>Indica si pasaron 30 minutos sin actividad (RF-02, RNF-09).</summary>
    public bool HaVencido() => DateTime.Now - UltimaActividad >= TimeSpan.FromMinutes(MinutosSinActividad);

    /// <summary>Exige una sesión abierta y devuelve su usuario (RF-03).</summary>
    public Usuario ExigirSesion()
    {
        if (Usuario is null || HaVencido())
        {
            throw new ReglaNegocioException("La sesión se cerró. Inicie sesión para continuar.");
        }
        return Usuario;
    }

    /// <summary>Exige una sesión con el rol Administrador (RF-03, RN-07).</summary>
    public Usuario ExigirAdministrador()
    {
        Usuario usuario = ExigirSesion();
        if (!usuario.EsAdministrador())
        {
            throw new ReglaNegocioException("Esta operación es solo para el Administrador.");
        }
        return usuario;
    }
}
