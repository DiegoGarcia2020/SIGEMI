using SIGEMI.Entidades;
using SIGEMI.Negocio;

namespace SIGEMI.Pruebas;

[TestClass]
public class AccesoServicePruebas : PruebaConBase
{
    private AccesoService Acceso => new(Sesion, Conexion);

    [TestMethod]
    public void IniciarSesion_DatosCorrectos_AbreLaSesionYRegistraElAcceso()
    {
        Sesion.Cerrar();

        Usuario usuario = Acceso.IniciarSesion(" CAJERO ", Contrasena);

        Assert.AreEqual(NombreRol.CAJERO, usuario.Rol.NombreRol);
        Assert.AreSame(usuario, Sesion.Usuario);
        Assert.AreEqual(1, BaseDePruebas.Consultar<int>(
            "SELECT COUNT(*) FROM dbo.usuario WHERE nombre_usuario = 'cajero' AND ultimo_acceso IS NOT NULL;"));
    }

    [TestMethod]
    [DataRow("cajero", "Incorrecta1")]
    [DataRow("nadie", Contrasena)]
    [DataRow("' OR 1 = 1 --", Contrasena)]
    public void IniciarSesion_AlgunDatoIncorrecto_DaElMismoMensaje(string nombre, string contrasena)
    {
        Sesion.Cerrar();

        Assert.AreEqual("Usuario o contraseña incorrectos",
            Rechaza(() => Acceso.IniciarSesion(nombre, contrasena)).Message);
        Assert.IsNull(Sesion.Usuario);
    }

    [TestMethod]
    public void IniciarSesion_UsuarioDesactivado_DaElMismoMensaje()
    {
        new UsuarioService(Sesion, Conexion).Desactivar(Cajero.IdUsuario);

        Assert.AreEqual("Usuario o contraseña incorrectos",
            Rechaza(() => Acceso.IniciarSesion("cajero", Contrasena)).Message);
    }

    [TestMethod]
    public void CrearPrimerAdministrador_BaseNueva_PermiteEntrarConAdmin()
    {
        BaseDePruebas.Restaurar();
        Sesion.Cerrar();
        Assert.IsFalse(Acceso.HayAdministrador());

        Acceso.CrearPrimerAdministrador("Inicial2026");

        Assert.IsTrue(Acceso.IniciarSesion("admin", "Inicial2026").EsAdministrador());
        Rechaza(() => Acceso.CrearPrimerAdministrador("Otra20260"));
    }

    [TestMethod]
    public void RecuperarAdministrador_ContrasenaNueva_ReemplazaLaAnterior()
    {
        Sesion.Cerrar();

        Assert.AreEqual("jefa", Acceso.RecuperarAdministrador("Nueva2026"));

        Rechaza(() => Acceso.IniciarSesion("jefa", Contrasena));
        Acceso.IniciarSesion("jefa", "Nueva2026");
        Acceso.CerrarSesion();
        Assert.IsNull(Sesion.Usuario);
    }
}
