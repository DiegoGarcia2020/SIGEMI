using System.Text.Json;

namespace SIGEMI.Entidades;

/// <summary>Datos de configuracion.json, junto al programa (A5, DA-06).</summary>
public class Configuracion
{
    private const string Archivo = "configuracion.json";

    public string Servidor { get; set; } = "";
    public string BaseDatos { get; set; } = "";
    public string NombreLocal { get; set; } = "";
    public string CarpetaRespaldos { get; set; } = "";
    public string ClaveAppCifrada { get; set; } = "";
    public string ClaveAdminCifrada { get; set; } = "";

    public static Configuracion Cargar()
    {
        try
        {
            string texto = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, Archivo));
            return JsonSerializer.Deserialize<Configuracion>(texto) ?? throw new JsonException("Archivo vacío");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        {
            throw new ReglaNegocioException("No se pudo leer configuracion.json. Vuelva a configurar SIGEMI.", error);
        }
    }
}
