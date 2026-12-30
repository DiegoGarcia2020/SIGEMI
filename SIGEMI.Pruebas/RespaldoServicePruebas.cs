using Microsoft.Data.SqlClient;
using SIGEMI.Datos;
using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;
using SIGEMI.Negocio;

namespace SIGEMI.Pruebas;

/// <summary>Usa una copia de la base: la que tiene una instantánea no se puede cambiar de nombre.</summary>
[TestClass]
public class RespaldoServicePruebas : PruebaConBase
{
    private const string Copia = "SIGEMI_PRUEBAS_COPIA";

    private readonly ConexionBD _conexion = BaseDePruebas.CrearConexion(Copia);
    private string _carpeta = "";
    private string _usb = "";

    private RespaldoService Respaldos => new(Sesion, _conexion, _usb);

    [TestInitialize]
    public void CopiarBase()
    {
        string raiz = Path.Combine(BaseDePruebas.Carpeta, Guid.NewGuid().ToString("N"));
        _carpeta = Path.Combine(raiz, "respaldos");
        _usb = Path.Combine(raiz, "usb");
        Directory.CreateDirectory(_carpeta);
        _conexion.Configuracion.CarpetaRespaldos = _carpeta;
        string archivo = Path.Combine(raiz, "copia");
        QuitarCopia();
        BaseDePruebas.EnMaster($"""
            BACKUP DATABASE SIGEMI_PRUEBAS TO DISK = '{archivo}.tmp' WITH INIT;
            DECLARE @d SYSNAME, @l SYSNAME;
            SELECT @d = name FROM SIGEMI_PRUEBAS.sys.database_files WHERE type = 0;
            SELECT @l = name FROM SIGEMI_PRUEBAS.sys.database_files WHERE type = 1;
            RESTORE DATABASE {Copia} FROM DISK = '{archivo}.tmp'
               WITH MOVE @d TO '{archivo}.mdf', MOVE @l TO '{archivo}.ldf';
            ALTER AUTHORIZATION ON DATABASE::{Copia} TO sigemi_admin;
            """);
    }

    [TestCleanup]
    public void QuitarCopia()
    {
        SqlConnection.ClearAllPools();
        BaseDePruebas.EnMaster($"IF DB_ID('{Copia}') IS NOT NULL DROP DATABASE {Copia};");
    }

    [TestMethod]
    public void GenerarRespaldo_ConMemoriaUsb_DejaDosCopiasYConservaTreinta()
    {
        for (int i = 10; i < 45; i++)
        {
            File.WriteAllText(Path.Combine(_carpeta, $"SIGEMI_20200101_0000{i}000.bak"), "antiguo");
        }
        File.WriteAllText(Path.Combine(_carpeta, "otro.bak"), "no es de SIGEMI");

        ResultadoRespaldoDTO resultado = Respaldos.GenerarRespaldo();

        Assert.IsTrue(resultado.CopiaEnUsb);
        Assert.HasCount(30, Directory.GetFiles(_carpeta, "SIGEMI_*.bak"));
        Assert.IsTrue(File.Exists(resultado.Ruta));
        Assert.IsTrue(File.Exists(Path.Combine(_carpeta, "otro.bak")));
        Assert.HasCount(31, Respaldos.ListarRespaldos());
    }

    [TestMethod]
    public void RestaurarRespaldo_DesdeLaMemoriaUsb_VuelveALosDatosAnteriores()
    {
        var catalogo = new CatalogoService(Sesion, _conexion);
        catalogo.GuardarCategoria(new Categoria { NombreCategoria = "Antes" });
        string archivo = Path.GetFileName(Respaldos.GenerarRespaldo().Ruta);
        catalogo.GuardarCategoria(new Categoria { NombreCategoria = "Después" });
        File.Delete(Path.Combine(_carpeta, archivo));

        Respaldos.RestaurarRespaldo(Path.Combine(_usb, archivo));

        Assert.IsNull(Sesion.Usuario);
        new AccesoService(Sesion, _conexion).IniciarSesion("jefa", Contrasena);
        List<Categoria> categorias = catalogo.ListarCategorias(false);
        Assert.IsTrue(categorias.Exists(c => c.NombreCategoria == "Antes"));
        Assert.IsFalse(categorias.Exists(c => c.NombreCategoria == "Después"));
        Assert.IsNull(BaseDePruebas.Ejecutar(
            $"SELECT name FROM sys.databases WHERE name LIKE '{Copia}[_]%';", "master"));

        // El estado anterior a la restauración quedó guardado y también se puede recuperar
        RespaldoDTO previo = Respaldos.ListarRespaldos().First(r => !r.EnMemoriaUsb && !r.Ruta.EndsWith(archivo));
        Respaldos.RestaurarRespaldo(previo.Ruta);
        new AccesoService(Sesion, _conexion).IniciarSesion("jefa", Contrasena);
        Assert.IsTrue(catalogo.ListarCategorias(false).Exists(c => c.NombreCategoria == "Después"));
    }

    [TestMethod]
    public void RestaurarRespaldo_ConCajaAbiertaOArchivoNoValido_NoCambiaNada()
    {
        string bueno = Respaldos.GenerarRespaldo().Ruta;
        string malo = Path.Combine(_carpeta, "SIGEMI_malo.bak");
        File.WriteAllText(malo, "esto no es un respaldo");
        Rechaza(() => Respaldos.RestaurarRespaldo(malo));
        string deOtraBase = Path.Combine(_carpeta, "SIGEMI_otra.bak");
        BaseDePruebas.EnMaster($"BACKUP DATABASE SIGEMI_PRUEBAS TO DISK = '{deOtraBase}';");
        Assert.AreEqual("El archivo elegido no es un respaldo de SIGEMI.",
            Rechaza(() => Respaldos.RestaurarRespaldo(deOtraBase)).Message);

        new CajaService(Sesion, _conexion).AbrirCaja(10m);
        Assert.StartsWith("Cierre la caja", Rechaza(() => Respaldos.RestaurarRespaldo(bueno)).Message);

        Assert.IsNotNull(Sesion.Usuario);
        Assert.IsNotNull(new CajaService(Sesion, _conexion).ConsultarCajaAbierta());
    }

    [TestMethod]
    public void Respaldos_Cajero_LanzanReglaNegocio()
    {
        Sesion.Iniciar(Cajero);

        Rechaza(() => Respaldos.GenerarRespaldo());
        Rechaza(() => Respaldos.ListarRespaldos());
        Rechaza(() => Respaldos.RestaurarRespaldo("cualquiera"));
    }

    [TestMethod]
    public void RestaurarRespaldo_CopiaLocalDanada_UsaElArchivoDeLaMemoriaUsb()
    {
        var catalogo = new CatalogoService(Sesion, _conexion);
        catalogo.GuardarCategoria(new Categoria { NombreCategoria = "Antes" });
        string archivo = Path.GetFileName(Respaldos.GenerarRespaldo().Ruta);
        catalogo.GuardarCategoria(new Categoria { NombreCategoria = "Después" });
        File.WriteAllText(Path.Combine(_carpeta, archivo), "copia dañada");

        Respaldos.RestaurarRespaldo(Path.Combine(_usb, archivo));

        new AccesoService(Sesion, _conexion).IniciarSesion("jefa", Contrasena);
        Assert.IsFalse(catalogo.ListarCategorias(false).Exists(c => c.NombreCategoria == "Después"));
        Assert.AreEqual("copia dañada", File.ReadAllText(Path.Combine(_carpeta, archivo)));
        Assert.IsEmpty(Directory.GetFiles(_carpeta, "*.tmp"));
    }
}
