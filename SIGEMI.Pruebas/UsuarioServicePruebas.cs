using SIGEMI.Entidades;
using SIGEMI.Negocio;

namespace SIGEMI.Pruebas;

[TestClass]
public class UsuarioServicePruebas : PruebaConBase
{
    private UsuarioService Usuarios => new(Sesion, Conexion);

    [TestMethod]
    public void Crear_DatosValidos_ApareceEnLaListaYPuedeEntrar()
    {
        int id = Usuarios.Crear("maria", "María Pérez", NombreRol.CAJERO, "Maria2026");

        Assert.AreEqual("María Pérez", Usuarios.Listar().Single(u => u.IdUsuario == id).NombreCompleto);
        new AccesoService(Sesion, Conexion).IniciarSesion("maria", "Maria2026");
    }

    [TestMethod]
    [DataRow("cajero", "Repetido", "Clave2026")]
    [DataRow("nuevo", "Clave corta", "1234567")]
    [DataRow("con espacio", "Nombre", "Clave2026")]
    [DataRow("nuevo", " ", "Clave2026")]
    public void Crear_DatosNoValidos_LanzaReglaNegocio(string nombre, string completo, string contrasena)
    {
        Rechaza(() => Usuarios.Crear(nombre, completo, NombreRol.CAJERO, contrasena));
        Assert.AreEqual(2, Contar("usuario"));
    }

    [TestMethod]
    public void Actualizar_OtroUsuario_CambiaNombreYRol()
    {
        Usuarios.Actualizar(Cajero.IdUsuario, "Nombre nuevo", NombreRol.ADMINISTRADOR);

        Usuario usuario = Usuarios.Listar().Single(u => u.IdUsuario == Cajero.IdUsuario);
        Assert.AreEqual("Nombre nuevo", usuario.NombreCompleto);
        Assert.IsTrue(usuario.EsAdministrador());
    }

    [TestMethod]
    public void CambiarContrasena_ContrasenaNueva_ReemplazaLaAnterior()
    {
        Usuarios.CambiarContrasena(Cajero.IdUsuario, "Cambiada2026");

        new AccesoService(Sesion, Conexion).IniciarSesion("cajero", "Cambiada2026");
    }

    [TestMethod]
    public void Desactivar_PropioUsuarioOUltimoAdministrador_LanzaReglaNegocio()
    {
        Rechaza(() => Usuarios.Desactivar(Administrador.IdUsuario));
        Rechaza(() => Usuarios.Actualizar(Administrador.IdUsuario, "Jefa", NombreRol.CAJERO));

        // Otra sesión de administrador que ya no existe en la base: la regla la aplica el disparador T18
        Sesion.Iniciar(new Usuario { IdUsuario = 99, Rol = new Rol { NombreRol = NombreRol.ADMINISTRADOR } });
        Assert.StartsWith("Es el último administrador",
            Rechaza(() => Usuarios.Desactivar(Administrador.IdUsuario)).Message);
    }

    [TestMethod]
    public void TodasLasOperaciones_Cajero_LanzanReglaNegocio()
    {
        Sesion.Iniciar(Cajero);

        Rechaza(() => Usuarios.Listar());
        Rechaza(() => Usuarios.Crear("otro", "Otro", NombreRol.ADMINISTRADOR, "Clave2026"));
        Rechaza(() => Usuarios.Actualizar(Cajero.IdUsuario, "Yo", NombreRol.ADMINISTRADOR));
        Rechaza(() => Usuarios.CambiarContrasena(Administrador.IdUsuario, "Clave2026"));
        Rechaza(() => Usuarios.Desactivar(Administrador.IdUsuario));
    }
}
