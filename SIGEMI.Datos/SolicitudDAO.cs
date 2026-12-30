using System.Data;
using Microsoft.Data.SqlClient;
using SIGEMI.Entidades;

namespace SIGEMI.Datos;

/// <summary>Productos solicitados por los clientes (D8).</summary>
public class SolicitudDAO(ConexionBD conexion)
{
    private readonly ConexionBD _conexion = conexion;

    /// <summary>Bloquea la solicitud pendiente. HOLDLOCK evita que otra operación cree la misma a la vez.</summary>
    public ProductoSolicitado? BuscarPendiente(string descripcion, SqlTransaction tx)
    {
        const string Sql = """
            SELECT TOP (1) id_solicitud, descripcion_producto, numero_solicitudes, estado_solicitud,
                   fecha_primera_solicitud, fecha_ultima_solicitud
              FROM dbo.producto_solicitado WITH (UPDLOCK, HOLDLOCK)
             WHERE descripcion_producto = @descripcion
               AND estado_solicitud = 'PENDIENTE'
             ORDER BY id_solicitud;
            """;
        using var comando = new SqlCommand(Sql, tx.Connection, tx);
        comando.Agregar("@descripcion", SqlDbType.NVarChar, descripcion);
        using SqlDataReader lector = comando.ExecuteReader();
        return lector.Read() ? Leer(lector) : null;
    }

    public void Insertar(ProductoSolicitado solicitud, SqlTransaction tx)
    {
        const string Sql = """
            INSERT INTO dbo.producto_solicitado (id_producto, id_usuario, descripcion_producto)
            VALUES (@id_producto, @id_usuario, @descripcion);
            """;
        using var comando = new SqlCommand(Sql, tx.Connection, tx);
        comando.Agregar("@id_producto", SqlDbType.Int, solicitud.Producto?.IdProducto);
        comando.Agregar("@id_usuario", SqlDbType.Int, solicitud.Usuario.IdUsuario);
        comando.Agregar("@descripcion", SqlDbType.NVarChar, solicitud.DescripcionProducto);
        comando.ExecuteNonQuery();
    }

    public void SumarSolicitud(int idSolicitud, SqlTransaction tx)
    {
        const string Sql = """
            UPDATE dbo.producto_solicitado
               SET numero_solicitudes = numero_solicitudes + 1,
                   fecha_ultima_solicitud = SYSDATETIME()
             WHERE id_solicitud = @id_solicitud;
            """;
        using var comando = new SqlCommand(Sql, tx.Connection, tx);
        comando.Agregar("@id_solicitud", SqlDbType.Int, idSolicitud);
        comando.ExecuteNonQuery();
    }

    public List<ProductoSolicitado> ListarPendientes()
    {
        const string Sql = """
            SELECT id_solicitud, descripcion_producto, numero_solicitudes, estado_solicitud,
                   fecha_primera_solicitud, fecha_ultima_solicitud
              FROM dbo.producto_solicitado
             WHERE estado_solicitud = 'PENDIENTE'
             ORDER BY numero_solicitudes DESC, fecha_ultima_solicitud DESC;
            """;
        var solicitudes = new List<ProductoSolicitado>();
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            solicitudes.Add(Leer(lector));
        }
        return solicitudes;
    }

    public void Atender(int idSolicitud)
    {
        const string Sql = """
            UPDATE dbo.producto_solicitado
               SET estado_solicitud = 'ATENDIDA'
             WHERE id_solicitud = @id_solicitud;
            """;
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@id_solicitud", SqlDbType.Int, idSolicitud);
        comando.ExecuteNonQuery();
    }

    private static ProductoSolicitado Leer(SqlDataReader lector) => new()
    {
        IdSolicitud = lector.GetInt32("id_solicitud"),
        DescripcionProducto = lector.GetString("descripcion_producto"),
        NumeroSolicitudes = lector.GetInt32("numero_solicitudes"),
        EstadoSolicitud = lector.Valor<EstadoSolicitud>("estado_solicitud"),
        FechaPrimeraSolicitud = lector.GetDateTime("fecha_primera_solicitud"),
        FechaUltimaSolicitud = lector.GetDateTime("fecha_ultima_solicitud")
    };
}
