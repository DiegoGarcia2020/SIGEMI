using System.Data;
using Microsoft.Data.SqlClient;
using SIGEMI.Entidades;

namespace SIGEMI.Datos;

/// <summary>Usuarios y sus roles (D1).</summary>
public class UsuarioDAO(ConexionBD conexion)
{
    private const string Consulta = """
        SELECT u.id_usuario, u.nombre_usuario, u.nombre_completo, u.contrasena_hash, u.activo, u.fecha_creacion,
               u.ultimo_acceso, r.id_rol, r.nombre_rol
          FROM dbo.usuario u
          JOIN dbo.rol r ON r.id_rol = u.id_rol
        """;

    private readonly ConexionBD _conexion = conexion;

    public Usuario? BuscarPorNombre(string nombreUsuario)
    {
        const string Sql = Consulta + " WHERE u.nombre_usuario = @nombre_usuario;";
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@nombre_usuario", SqlDbType.VarChar, nombreUsuario);
        using SqlDataReader lector = comando.ExecuteReader();
        return lector.Read() ? Leer(lector) : null;
    }

    public Usuario? Obtener(int idUsuario)
    {
        const string Sql = Consulta + " WHERE u.id_usuario = @id_usuario;";
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@id_usuario", SqlDbType.Int, idUsuario);
        using SqlDataReader lector = comando.ExecuteReader();
        return lector.Read() ? Leer(lector) : null;
    }

    public List<Usuario> Listar()
    {
        const string Sql = Consulta + " ORDER BY u.activo DESC, u.nombre_completo;";
        var usuarios = new List<Usuario>();
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            usuarios.Add(Leer(lector));
        }
        return usuarios;
    }

    public int ContarAdministradoresActivos()
    {
        const string Sql = """
            SELECT COUNT(*)
              FROM dbo.usuario u
              JOIN dbo.rol r ON r.id_rol = u.id_rol
             WHERE r.nombre_rol = 'ADMINISTRADOR'
               AND u.activo = 1;
            """;
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        return (int)comando.ExecuteScalar();
    }

    public int Insertar(Usuario usuario)
    {
        const string Sql = """
            INSERT INTO dbo.usuario (id_rol, nombre_usuario, nombre_completo, contrasena_hash)
            SELECT id_rol, @nombre_usuario, @nombre_completo, @contrasena_hash
              FROM dbo.rol
             WHERE nombre_rol = @nombre_rol;
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        AgregarDatos(comando, usuario);
        return (int)comando.ExecuteScalar();
    }

    public void Actualizar(Usuario usuario)
    {
        const string Sql = """
            UPDATE dbo.usuario
               SET id_rol = (SELECT id_rol FROM dbo.rol WHERE nombre_rol = @nombre_rol),
                   nombre_usuario = @nombre_usuario,
                   nombre_completo = @nombre_completo,
                   contrasena_hash = @contrasena_hash,
                   activo = @activo
             WHERE id_usuario = @id_usuario;
            """;
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        AgregarDatos(comando, usuario);
        comando.Agregar("@activo", SqlDbType.Bit, usuario.Activo);
        comando.Agregar("@id_usuario", SqlDbType.Int, usuario.IdUsuario);
        comando.ExecuteNonQuery();
    }

    public void RegistrarAcceso(int idUsuario)
    {
        const string Sql = "UPDATE dbo.usuario SET ultimo_acceso = SYSDATETIME() WHERE id_usuario = @id_usuario;";
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@id_usuario", SqlDbType.Int, idUsuario);
        comando.ExecuteNonQuery();
    }

    private static void AgregarDatos(SqlCommand comando, Usuario usuario)
    {
        comando.Agregar("@nombre_rol", SqlDbType.VarChar, usuario.Rol.NombreRol.ToString());
        comando.Agregar("@nombre_usuario", SqlDbType.VarChar, usuario.NombreUsuario);
        comando.Agregar("@nombre_completo", SqlDbType.NVarChar, usuario.NombreCompleto);
        comando.Agregar("@contrasena_hash", SqlDbType.VarChar, usuario.ContrasenaHash);
    }

    private static Usuario Leer(SqlDataReader lector) => new()
    {
        IdUsuario = lector.GetInt32("id_usuario"),
        NombreUsuario = lector.GetString("nombre_usuario"),
        NombreCompleto = lector.GetString("nombre_completo"),
        ContrasenaHash = lector.GetString("contrasena_hash"),
        Activo = lector.GetBoolean("activo"),
        FechaCreacion = lector.GetDateTime("fecha_creacion"),
        UltimoAcceso = lector.FechaONula("ultimo_acceso"),
        Rol = new Rol { IdRol = lector.GetInt32("id_rol"), NombreRol = lector.Valor<NombreRol>("nombre_rol") }
    };
}
