using Microsoft.Data.SqlClient;
using SIGEMI.Datos;
using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;

namespace SIGEMI.Negocio;

/// <summary>Respaldo y restauración de la base, solo para el Administrador (RF-28, RF-29).</summary>
public class RespaldoService(SesionActual sesion, ConexionBD conexion, string? carpetaUsb = null)
{
    private const string Patron = "SIGEMI_*.bak";
    private const string CarpetaEnUsb = "SIGEMI_respaldos";
    private const int RespaldosQueSeConservan = 30;

    private readonly SesionActual _sesion = sesion;
    private readonly RespaldoDAO _respaldoDAO = new(conexion);
    private readonly CajaDAO _cajaDAO = new(conexion);
    private readonly Configuracion _configuracion = conexion.Configuracion;
    private readonly string? _carpetaUsb = carpetaUsb;

    public RespaldoService(SesionActual sesion) : this(sesion, new ConexionBD(Configuracion.Cargar()))
    {
    }

    /// <summary>Respalda, comprueba el archivo, lo copia a la memoria USB y conserva los 30 últimos (RF-28).</summary>
    public ResultadoRespaldoDTO GenerarRespaldo()
    {
        _sesion.ExigirAdministrador();
        string ruta = CrearArchivo();
        bool copiado = CopiarAUsb(ruta);
        Depurar(_configuracion.CarpetaRespaldos);
        return new ResultadoRespaldoDTO { Ruta = ruta, CopiaEnUsb = copiado };
    }

    /// <summary>Lista los respaldos de la carpeta y la memoria USB, del más nuevo al más antiguo (RF-29).</summary>
    public List<RespaldoDTO> ListarRespaldos()
    {
        _sesion.ExigirAdministrador();
        return [.. Leer(_configuracion.CarpetaRespaldos, false)
            .Concat(Leer(BuscarCarpetaUsb(), true))
            .OrderByDescending(r => r.Fecha)];
    }

    /// <summary>
    /// Reemplaza la base por la de un respaldo (RF-29; A5, E-5). Guarda antes el estado actual y restaura en una base
    /// temporal, para que un fallo no deje los datos a medias. Al terminar cierra la sesión.
    /// </summary>
    public void RestaurarRespaldo(string ruta)
    {
        _sesion.ExigirAdministrador();
        string? copia = null;
        try
        {
            if (_cajaDAO.ObtenerAbierta() is not null)
            {
                throw new ReglaNegocioException("Cierre la caja antes de restaurar un respaldo.");
            }
            copia = CopiarALaCarpeta(ruta);
            _respaldoDAO.Verificar(copia);
            CrearArchivo();
            Restaurar(copia);
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
        finally
        {
            EliminarCopia(copia);
        }
        _sesion.Cerrar();
    }

    private void Restaurar(string ruta)
    {
        try
        {
            _respaldoDAO.RestaurarEnTemporal(ruta);
            _respaldoDAO.CambiarBase();
        }
        catch (SqlException)
        {
            _respaldoDAO.EliminarTemporal();
            throw;
        }
    }

    private string CrearArchivo()
    {
        string ruta = Path.Combine(_configuracion.CarpetaRespaldos, $"SIGEMI_{DateTime.Now:yyyyMMdd_HHmmssfff}.bak");
        try
        {
            Directory.CreateDirectory(_configuracion.CarpetaRespaldos);
            _respaldoDAO.Respaldar(ruta);
            _respaldoDAO.Verificar(ruta);
            return ruta;
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            throw new ReglaNegocioException("No se pudo usar la carpeta de respaldos. Revise sus permisos.", error);
        }
    }

    // El respaldo de la computadora ya es válido: si falla la copia se avisa, pero no se pierde lo hecho
    private bool CopiarAUsb(string ruta)
    {
        string? carpeta = BuscarCarpetaUsb();
        if (carpeta is null)
        {
            return false;
        }
        try
        {
            Directory.CreateDirectory(carpeta);
            File.Copy(ruta, Path.Combine(carpeta, Path.GetFileName(ruta)), true);
            Depurar(carpeta);
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            Registro.Escribir("No se pudo copiar el respaldo a la memoria USB", error);
            return false;
        }
    }

    // SQL Server puede no tener acceso a la memoria USB: el archivo elegido se copia primero a la carpeta.
    // La copia lleva un nombre propio para no confundirla con otro respaldo que se llame igual (RTF-14, H01)
    private string CopiarALaCarpeta(string ruta)
    {
        string copia = Path.Combine(_configuracion.CarpetaRespaldos, $"restaurar_{Guid.NewGuid():N}.tmp");
        try
        {
            Directory.CreateDirectory(_configuracion.CarpetaRespaldos);
            File.Copy(ruta, copia);
            return copia;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            throw new ReglaNegocioException("No se pudo leer el respaldo elegido.", error);
        }
    }

    private static void EliminarCopia(string? copia)
    {
        try
        {
            if (copia is not null)
            {
                File.Delete(copia);
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            Registro.Escribir("No se pudo eliminar la copia temporal del respaldo", error);
        }
    }

    private string? BuscarCarpetaUsb()
    {
        if (_carpetaUsb is not null)
        {
            return _carpetaUsb;
        }
        DriveInfo? memoria = DriveInfo.GetDrives().FirstOrDefault(d => d.DriveType == DriveType.Removable && d.IsReady);
        return memoria is null ? null : Path.Combine(memoria.RootDirectory.FullName, CarpetaEnUsb);
    }

    private static List<RespaldoDTO> Leer(string? carpeta, bool enUsb)
    {
        if (!Directory.Exists(carpeta))
        {
            return [];
        }
        return [.. new DirectoryInfo(carpeta).GetFiles(Patron).Select(a => new RespaldoDTO
        {
            Ruta = a.FullName,
            Fecha = a.LastWriteTime,
            TamanoBytes = a.Length,
            EnMemoriaUsb = enUsb
        })];
    }

    // Solo borra archivos con el nombre que pone SIGEMI. La fecha va en el nombre, así que el orden es el alfabético
    private static void Depurar(string carpeta)
    {
        try
        {
            foreach (FileInfo antiguo in new DirectoryInfo(carpeta).GetFiles(Patron)
                .OrderByDescending(a => a.Name)
                .Skip(RespaldosQueSeConservan))
            {
                antiguo.Delete();
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            Registro.Escribir("No se pudieron eliminar los respaldos antiguos", error);
        }
    }
}
