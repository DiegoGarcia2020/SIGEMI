using Microsoft.Data.SqlClient;
using SIGEMI.Datos;
using SIGEMI.Entidades;

namespace SIGEMI.Negocio;

/// <summary>Inicio y cierre de sesión, y creación del primer administrador (RF-01, RF-02).</summary>
public class AccesoService(SesionActual sesion, ConexionBD conexion)
{
    private const string NombreInicial = "admin";

    private readonly SesionActual _sesion = sesion;
    private readonly UsuarioDAO _usuarioDAO = new(conexion);

    public AccesoService(SesionActual sesion) : this(sesion, new ConexionBD(Configuracion.Cargar()))
    {
    }

    /// <summary>Comprueba el usuario y la contraseña y abre la sesión (RF-01).</summary>
    /// <exception cref="ReglaNegocioException">Algún dato no es correcto; el mensaje no dice cuál.</exception>
    public Usuario IniciarSesion(string nombreUsuario, string contrasena)
    {
        Usuario? usuario = _usuarioDAO.BuscarPorNombre(nombreUsuario.Trim());
        if (usuario is null || !usuario.Activo || !usuario.VerificarContrasena(contrasena))
        {
            throw new ReglaNegocioException("Usuario o contraseña incorrectos");
        }

        try
        {
            _usuarioDAO.RegistrarAcceso(usuario.IdUsuario);
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
        _sesion.Iniciar(usuario);
        return usuario;
    }

    /// <summary>Cierra la sesión a pedido o por inactividad (RF-02).</summary>
    public void CerrarSesion() => _sesion.Cerrar();

    /// <summary>Indica si ya hay un administrador activo. Si no, se pide la contraseña inicial (A5, E-3).</summary>
    public bool HayAdministrador() => _usuarioDAO.ContarAdministradoresActivos() > 0;

    /// <summary>Crea el usuario «admin» la primera vez que se abre el sistema (RF-01; A5, E-3).</summary>
    public void CrearPrimerAdministrador(string contrasena)
    {
        if (HayAdministrador())
        {
            throw new ReglaNegocioException("Ya existe un administrador. Inicie sesión con su usuario.");
        }

        var usuario = new Usuario { NombreUsuario = NombreInicial, NombreCompleto = "Administrador" };
        usuario.Rol.NombreRol = NombreRol.ADMINISTRADOR;
        usuario.EstablecerContrasena(contrasena);
        try
        {
            _usuarioDAO.Insertar(usuario);
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
    }

    /// <summary>
    /// Cambia la contraseña de un administrador activo, «admin» si existe, y devuelve su nombre de usuario.
    /// Solo la usa Program en el modo de recuperación, que exige una cuenta administradora de Windows (DA-08).
    /// </summary>
    public string RecuperarAdministrador(string contrasena)
    {
        Usuario usuario = _usuarioDAO.Listar()
            .Where(u => u.Activo && u.EsAdministrador())
            .OrderBy(u => u.NombreUsuario == NombreInicial ? 0 : 1)
            .ThenBy(u => u.IdUsuario)
            .FirstOrDefault()
            ?? throw new ReglaNegocioException("No hay un administrador. Abra SIGEMI para crear el primero.");
        usuario.EstablecerContrasena(contrasena);
        try
        {
            _usuarioDAO.Actualizar(usuario);
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
        Registro.Escribir($"Se recuperó la contraseña del usuario {usuario.NombreUsuario} (DA-08)");
        return usuario.NombreUsuario;
    }
}
