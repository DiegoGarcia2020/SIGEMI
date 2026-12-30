using Microsoft.Data.SqlClient;
using SIGEMI.Datos;
using SIGEMI.Entidades;

namespace SIGEMI.Negocio;

/// <summary>Gestión de usuarios, solo para el Administrador (RF-04).</summary>
public class UsuarioService(SesionActual sesion, ConexionBD conexion)
{
    private readonly SesionActual _sesion = sesion;
    private readonly UsuarioDAO _usuarioDAO = new(conexion);

    public UsuarioService(SesionActual sesion) : this(sesion, new ConexionBD(Configuracion.Cargar()))
    {
    }

    /// <summary>Lista todos los usuarios, primero los activos (RF-04).</summary>
    public List<Usuario> Listar()
    {
        _sesion.ExigirAdministrador();
        return _usuarioDAO.Listar();
    }

    /// <summary>Crea un usuario y devuelve su id. Rechaza un nombre repetido (RF-04).</summary>
    public int Crear(string nombreUsuario, string nombreCompleto, NombreRol rol, string contrasena)
    {
        _sesion.ExigirAdministrador();
        var usuario = new Usuario
        {
            NombreUsuario = Validacion.Texto(nombreUsuario, "el nombre de usuario", 30),
            NombreCompleto = Validacion.Texto(nombreCompleto, "el nombre completo", 100),
            Rol = new Rol { NombreRol = rol }
        };
        if (usuario.NombreUsuario.Any(char.IsWhiteSpace))
        {
            throw new ReglaNegocioException("El nombre de usuario no puede tener espacios.");
        }
        usuario.EstablecerContrasena(contrasena);
        try
        {
            return _usuarioDAO.Insertar(usuario);
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
    }

    /// <summary>Cambia el nombre completo y el rol. No quita el rol al último administrador (RF-04).</summary>
    public void Actualizar(int idUsuario, string nombreCompleto, NombreRol rol)
    {
        Usuario administrador = _sesion.ExigirAdministrador();
        Usuario usuario = Obtener(idUsuario);
        if (administrador.IdUsuario == idUsuario && rol != usuario.Rol.NombreRol)
        {
            throw new ReglaNegocioException("No puede cambiar su propio rol mientras usa el sistema.");
        }
        usuario.NombreCompleto = Validacion.Texto(nombreCompleto, "el nombre completo", 100);
        usuario.Rol.NombreRol = rol;
        Guardar(usuario);
    }

    /// <summary>Restablece la contraseña de cualquier usuario (RF-04, RNF-09).</summary>
    public void CambiarContrasena(int idUsuario, string contrasena)
    {
        _sesion.ExigirAdministrador();
        Usuario usuario = Obtener(idUsuario);
        usuario.EstablecerContrasena(contrasena);
        Guardar(usuario);
    }

    /// <summary>Desactiva un usuario; no lo borra (RF-04, RN-11).</summary>
    public void Desactivar(int idUsuario)
    {
        Usuario administrador = _sesion.ExigirAdministrador();
        if (administrador.IdUsuario == idUsuario)
        {
            throw new ReglaNegocioException("No puede desactivar su propio usuario mientras usa el sistema.");
        }
        Usuario usuario = Obtener(idUsuario);
        usuario.Activo = false;
        Guardar(usuario);
    }

    private Usuario Obtener(int idUsuario) =>
        _usuarioDAO.Obtener(idUsuario) ?? throw new ReglaNegocioException("El usuario no existe.");

    private void Guardar(Usuario usuario)
    {
        try
        {
            _usuarioDAO.Actualizar(usuario);
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
    }
}
