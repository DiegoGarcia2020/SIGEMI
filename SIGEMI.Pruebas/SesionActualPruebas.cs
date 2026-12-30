using SIGEMI.Entidades;
using SIGEMI.Negocio;

namespace SIGEMI.Pruebas;

[TestClass]
public class SesionActualPruebas
{
    private readonly SesionActual _sesion = new();

    [TestMethod]
    public void ExigirSesion_SinUsuario_LanzaReglaNegocio() =>
        Assert.ThrowsExactly<ReglaNegocioException>(() => _sesion.ExigirSesion());

    [TestMethod]
    public void ExigirAdministrador_Cajero_LanzaReglaNegocio()
    {
        _sesion.Iniciar(new Usuario { Rol = new Rol { NombreRol = NombreRol.CAJERO } });

        _sesion.ExigirSesion();
        Assert.ThrowsExactly<ReglaNegocioException>(() => _sesion.ExigirAdministrador());
    }

    [TestMethod]
    public void HaVencido_TreintaMinutosSinActividad_RechazaOperaciones()
    {
        _sesion.Iniciar(new Usuario { Rol = new Rol { NombreRol = NombreRol.ADMINISTRADOR } });
        _sesion.UltimaActividad = DateTime.Now.AddMinutes(-29);
        Assert.IsFalse(_sesion.HaVencido());

        _sesion.UltimaActividad = DateTime.Now.AddMinutes(-30);
        Assert.IsTrue(_sesion.HaVencido());
        Assert.ThrowsExactly<ReglaNegocioException>(() => _sesion.ExigirAdministrador());
    }

    [TestMethod]
    public void RegistrarActividad_SesionVencida_NoLaRenueva()
    {
        _sesion.Iniciar(new Usuario());
        _sesion.UltimaActividad = DateTime.Now.AddMinutes(-29);
        _sesion.RegistrarActividad();
        Assert.IsLessThan(1, (DateTime.Now - _sesion.UltimaActividad).TotalMinutes);

        _sesion.UltimaActividad = DateTime.Now.AddMinutes(-31);
        _sesion.RegistrarActividad();
        Assert.IsTrue(_sesion.HaVencido());

        _sesion.Iniciar(new Usuario());
        Assert.IsFalse(_sesion.HaVencido());
    }
}
