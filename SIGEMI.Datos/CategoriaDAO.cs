using System.Data;
using Microsoft.Data.SqlClient;
using SIGEMI.Entidades;

namespace SIGEMI.Datos;

/// <summary>Categorías de productos (D2).</summary>
public class CategoriaDAO(ConexionBD conexion)
{
    private readonly ConexionBD _conexion = conexion;

    public List<Categoria> Listar(bool incluirDesactivadas)
    {
        const string Sql = """
            SELECT id_categoria, nombre_categoria, activo
              FROM dbo.categoria
             WHERE activo = 1 OR @incluir_desactivadas = 1
             ORDER BY activo DESC, nombre_categoria;
            """;
        var categorias = new List<Categoria>();
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@incluir_desactivadas", SqlDbType.Bit, incluirDesactivadas);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            categorias.Add(new Categoria
            {
                IdCategoria = lector.GetInt32("id_categoria"),
                NombreCategoria = lector.GetString("nombre_categoria"),
                Activo = lector.GetBoolean("activo")
            });
        }
        return categorias;
    }

    public int Insertar(Categoria categoria)
    {
        const string Sql = """
            INSERT INTO dbo.categoria (nombre_categoria) VALUES (@nombre_categoria);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@nombre_categoria", SqlDbType.NVarChar, categoria.NombreCategoria);
        return (int)comando.ExecuteScalar();
    }

    public void Actualizar(Categoria categoria)
    {
        const string Sql = """
            UPDATE dbo.categoria
               SET nombre_categoria = @nombre_categoria,
                   activo = @activo
             WHERE id_categoria = @id_categoria;
            """;
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        comando.Agregar("@nombre_categoria", SqlDbType.NVarChar, categoria.NombreCategoria);
        comando.Agregar("@activo", SqlDbType.Bit, categoria.Activo);
        comando.Agregar("@id_categoria", SqlDbType.Int, categoria.IdCategoria);
        comando.ExecuteNonQuery();
    }
}
