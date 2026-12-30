using System.Data;
using Microsoft.Data.SqlClient;
using SIGEMI.Entidades;

namespace SIGEMI.Datos;

/// <summary>Respaldo y restauración con la cuenta sigemi_admin (F1).</summary>
public class RespaldoDAO(ConexionBD conexion)
{
    private const int SegundosMaximos = 600;

    private readonly ConexionBD _conexion = conexion;

    private string Base => _conexion.Configuracion.BaseDatos;
    private string Temporal => Base + "_RESTAURACION";
    private string Anterior => Base + "_ANTERIOR";

    public void Respaldar(string ruta)
    {
        const string Sql = "BACKUP DATABASE @base TO DISK = @ruta WITH INIT, CHECKSUM;";
        Ejecutar(Sql, comando =>
        {
            comando.Agregar("@base", SqlDbType.NVarChar, Base);
            comando.Agregar("@ruta", SqlDbType.NVarChar, ruta);
        });
    }

    /// <summary>Comprueba que el archivo sea un respaldo de esta base y que se pueda leer completo.</summary>
    public void Verificar(string ruta)
    {
        ExigirMismaBase(ruta);
        Ejecutar("RESTORE VERIFYONLY FROM DISK = @ruta WITH CHECKSUM;",
            comando => comando.Agregar("@ruta", SqlDbType.NVarChar, ruta));
    }

    /// <summary>Restaura en una base aparte, con archivos propios, sin tocar la base de trabajo (A5, E-5).</summary>
    public void RestaurarEnTemporal(string ruta)
    {
        const string Sql = """
            DECLARE @carpeta NVARCHAR(400) = CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS NVARCHAR(400));
            DECLARE @archivo_datos NVARCHAR(500) = @carpeta + @temporal + @marca + N'.mdf';
            DECLARE @archivo_registro NVARCHAR(500) = @carpeta + @temporal + @marca + N'.ldf';
            RESTORE DATABASE @temporal FROM DISK = @ruta
               WITH CHECKSUM, MOVE @datos TO @archivo_datos, MOVE @registro TO @archivo_registro;
            """;
        (string datos, string registro) = LeerArchivos(ruta);
        EliminarTemporal();
        Ejecutar(Sql, comando =>
        {
            comando.Agregar("@temporal", SqlDbType.NVarChar, Temporal);
            comando.Agregar("@marca", SqlDbType.NVarChar, DateTime.Now.ToString("_yyyyMMddHHmmss"));
            comando.Agregar("@ruta", SqlDbType.NVarChar, ruta);
            comando.Agregar("@datos", SqlDbType.NVarChar, datos);
            comando.Agregar("@registro", SqlDbType.NVarChar, registro);
        });
    }

    /// <summary>La base restaurada toma el nombre de la base de trabajo y la anterior se elimina.</summary>
    public void CambiarBase()
    {
        // Si falla el segundo cambio de nombre, la base original recupera el suyo y todo queda como estaba
        const string Sql = """
            DECLARE @b NVARCHAR(130) = QUOTENAME(@base), @t NVARCHAR(130) = QUOTENAME(@temporal),
                    @a NVARCHAR(130) = QUOTENAME(@anterior);
            EXEC (N'USE ' + @t + N'; ALTER USER sigemi_app WITH LOGIN = sigemi_app;');
            EXEC (N'ALTER DATABASE ' + @b + N' SET SINGLE_USER WITH ROLLBACK IMMEDIATE;');
            BEGIN TRY
                EXEC (N'ALTER DATABASE ' + @b + N' MODIFY NAME = ' + @a + N';');
                EXEC (N'ALTER DATABASE ' + @t + N' MODIFY NAME = ' + @b + N';');
            END TRY
            BEGIN CATCH
                IF DB_ID(@base) IS NULL
                    EXEC (N'ALTER DATABASE ' + @a + N' MODIFY NAME = ' + @b + N';');
                EXEC (N'ALTER DATABASE ' + @b + N' SET MULTI_USER;');
                THROW;
            END CATCH;
            EXEC (N'DROP DATABASE ' + @a + N';');
            """;
        SqlConnection.ClearAllPools();
        Ejecutar(Sql, comando =>
        {
            comando.Agregar("@base", SqlDbType.NVarChar, Base);
            comando.Agregar("@temporal", SqlDbType.NVarChar, Temporal);
            comando.Agregar("@anterior", SqlDbType.NVarChar, Anterior);
        });
    }

    public void EliminarTemporal()
    {
        const string Sql = """
            IF DB_ID(@temporal) IS NOT NULL
            BEGIN
                DECLARE @orden NVARCHAR(200) = N'DROP DATABASE ' + QUOTENAME(@temporal) + N';';
                EXEC (@orden);
            END;
            """;
        Ejecutar(Sql, comando => comando.Agregar("@temporal", SqlDbType.NVarChar, Temporal));
    }

    private void ExigirMismaBase(string ruta)
    {
        using SqlConnection conexion = _conexion.AbrirComoAdministrador();
        using var comando = new SqlCommand("RESTORE HEADERONLY FROM DISK = @ruta;", conexion);
        comando.Agregar("@ruta", SqlDbType.NVarChar, ruta);
        using SqlDataReader lector = comando.ExecuteReader();
        if (!lector.Read() || !Base.Equals(lector.TextoONulo("DatabaseName"), StringComparison.OrdinalIgnoreCase))
        {
            throw new ReglaNegocioException("El archivo elegido no es un respaldo de SIGEMI.");
        }
    }

    private (string Datos, string Registro) LeerArchivos(string ruta)
    {
        string datos = "";
        string registro = "";
        using SqlConnection conexion = _conexion.AbrirComoAdministrador();
        using var comando = new SqlCommand("RESTORE FILELISTONLY FROM DISK = @ruta;", conexion);
        comando.Agregar("@ruta", SqlDbType.NVarChar, ruta);
        using SqlDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            if (lector.GetString("Type") == "L")
            {
                registro = lector.GetString("LogicalName");
            }
            else
            {
                datos = lector.GetString("LogicalName");
            }
        }
        return (datos, registro);
    }

    private void Ejecutar(string sql, Action<SqlCommand> agregarParametros)
    {
        using SqlConnection conexion = _conexion.AbrirComoAdministrador();
#pragma warning disable CA2100 // Solo recibe las constantes de esta clase; los datos van en parámetros
        using var comando = new SqlCommand(sql, conexion);
#pragma warning restore CA2100
        comando.CommandTimeout = SegundosMaximos;
        agregarParametros(comando);
        comando.ExecuteNonQuery();
    }
}
