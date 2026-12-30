using System.Data;
using Microsoft.Data.SqlClient;
using SIGEMI.Entidades;

namespace SIGEMI.Datos;

/// <summary>Proveedores (D3).</summary>
public class ProveedorDAO(ConexionBD conexion)
{
    private readonly ConexionBD _conexion = conexion;

    public List<Proveedor> Listar()
    {
        const string Sql = """
            SELECT id_proveedor, nombre_proveedor, telefono, ruc, activo
              FROM dbo.proveedor
             WHERE activo = 1
             ORDER BY nombre_proveedor;
            """;
        var proveedores = new List<Proveedor>();
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            proveedores.Add(new Proveedor
            {
                IdProveedor = lector.GetInt32("id_proveedor"),
                NombreProveedor = lector.GetString("nombre_proveedor"),
                Telefono = lector.TextoONulo("telefono"),
                Ruc = lector.TextoONulo("ruc"),
                Activo = lector.GetBoolean("activo")
            });
        }
        return proveedores;
    }

    public int Insertar(Proveedor proveedor)
    {
        const string Sql = """
            INSERT INTO dbo.proveedor (nombre_proveedor, telefono, ruc) VALUES (@nombre_proveedor, @telefono, @ruc);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        AgregarDatos(comando, proveedor);
        return (int)comando.ExecuteScalar();
    }

    public void Actualizar(Proveedor proveedor)
    {
        const string Sql = """
            UPDATE dbo.proveedor
               SET nombre_proveedor = @nombre_proveedor,
                   telefono = @telefono,
                   ruc = @ruc,
                   activo = @activo
             WHERE id_proveedor = @id_proveedor;
            """;
        using SqlConnection conexion = _conexion.Abrir();
        using var comando = new SqlCommand(Sql, conexion);
        AgregarDatos(comando, proveedor);
        comando.Agregar("@activo", SqlDbType.Bit, proveedor.Activo);
        comando.Agregar("@id_proveedor", SqlDbType.Int, proveedor.IdProveedor);
        comando.ExecuteNonQuery();
    }

    private static void AgregarDatos(SqlCommand comando, Proveedor proveedor)
    {
        comando.Agregar("@nombre_proveedor", SqlDbType.NVarChar, proveedor.NombreProveedor);
        comando.Agregar("@telefono", SqlDbType.VarChar, proveedor.Telefono);
        comando.Agregar("@ruc", SqlDbType.VarChar, proveedor.Ruc);
    }
}
