namespace SIGEMI.Entidades.DTO;

/// <summary>Archivo de respaldo disponible.</summary>
public class RespaldoDTO
{
    public string Ruta { get; set; } = "";
    public DateTime Fecha { get; set; }
    public long TamanoBytes { get; set; }
    public bool EnMemoriaUsb { get; set; }
}
