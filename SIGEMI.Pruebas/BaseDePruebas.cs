using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using SIGEMI.Datos;
using SIGEMI.Entidades;

[assembly: DoNotParallelize]

namespace SIGEMI.Pruebas;

/// <summary>
/// Devuelve la base de pruebas a su estado inicial antes de cada prueba (A13, E62).
/// La base se crea con base-datos/sqlserver/preparar_pruebas.ps1. Para usar otro servidor, las variables
/// SIGEMI_PRUEBAS_SERVIDOR, SIGEMI_PRUEBAS_CARPETA, SIGEMI_APP_CLAVE y SIGEMI_ADMIN_CLAVE reemplazan los valores.
/// </summary>
[TestClass]
public static class BaseDePruebas
{
    public const string Base = "SIGEMI_PRUEBAS";

    public static string Servidor { get; } = Variable("SIGEMI_PRUEBAS_SERVIDOR", @"(localdb)\SigemiPruebas");

    /// <summary>SQL Server debe poder escribir en esta carpeta.</summary>
    public static string Carpeta { get; } =
        Variable("SIGEMI_PRUEBAS_CARPETA", Path.Combine(Path.GetTempPath(), "SIGEMI_pruebas"));

    public static ConexionBD Conexion { get; } = CrearConexion(Base);

    public static ConexionBD CrearConexion(string baseDatos) => new(new Configuracion
    {
        Servidor = Servidor,
        BaseDatos = baseDatos,
        NombreLocal = "Minimarket de prueba",
        CarpetaRespaldos = Path.Combine(Carpeta, "respaldos"),
        ClaveAppCifrada = Cifrar(Variable("SIGEMI_APP_CLAVE", "Clave_App_Prueba_2")),
        ClaveAdminCifrada = Cifrar(Variable("SIGEMI_ADMIN_CLAVE", "Clave_Admin_Prueba_1"))
    });

    [AssemblyInitialize]
    public static void CrearInstantanea(TestContext contexto)
    {
        Registro.Archivo = Path.Combine(Carpeta, "errores.log");
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("es-EC");
        CultureInfo.CurrentCulture = CultureInfo.DefaultThreadCurrentCulture;
        EnMaster("""
            IF DB_ID('SIGEMI_PRUEBAS_FOTO') IS NOT NULL DROP DATABASE SIGEMI_PRUEBAS_FOTO;
            DECLARE @nombre SYSNAME, @archivo NVARCHAR(400);
            SELECT @nombre = name, @archivo = physical_name + '.foto'
              FROM SIGEMI_PRUEBAS.sys.database_files
             WHERE type = 0;
            EXEC ('CREATE DATABASE SIGEMI_PRUEBAS_FOTO ON (NAME = [' + @nombre + '], FILENAME = ''' + @archivo
                + ''') AS SNAPSHOT OF SIGEMI_PRUEBAS');
            """);
    }

    [AssemblyCleanup]
    public static void EliminarInstantanea()
    {
        Restaurar();
        EnMaster("DROP DATABASE SIGEMI_PRUEBAS_FOTO;");
    }

    public static void Restaurar()
    {
        SqlConnection.ClearAllPools();
        EnMaster("""
            ALTER DATABASE SIGEMI_PRUEBAS SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
            RESTORE DATABASE SIGEMI_PRUEBAS FROM DATABASE_SNAPSHOT = 'SIGEMI_PRUEBAS_FOTO';
            ALTER DATABASE SIGEMI_PRUEBAS SET MULTI_USER;
            """);
    }

    public static T Consultar<T>(string sql, string baseDatos = Base) => (T)Ejecutar(sql, baseDatos)!;

    public static void EnMaster(string sql) => Ejecutar(sql, "master");

    /// <summary>Cambia datos con la cuenta de Windows, para preparar casos que sigemi_app no puede crear.</summary>
    public static object? Ejecutar(string sql, string baseDatos = Base)
    {
        using var conexion = new SqlConnection(
            $"Server={Servidor};Database={baseDatos};Integrated Security=true;TrustServerCertificate=true");
        conexion.Open();
#pragma warning disable CA2100 // Texto escrito en las pruebas, sin datos del usuario
        using var comando = new SqlCommand(sql, conexion);
#pragma warning restore CA2100
        return comando.ExecuteScalar();
    }

    private static string Variable(string nombre, string porDefecto) =>
        Environment.GetEnvironmentVariable(nombre) ?? porDefecto;

    private static string Cifrar(string clave) => Convert.ToBase64String(
        ProtectedData.Protect(Encoding.UTF8.GetBytes(clave), null, DataProtectionScope.LocalMachine));
}
