namespace SIGEMI.Entidades.DTO;

/// <summary>Resultado de generar un respaldo.</summary>
public class ResultadoRespaldoDTO
{
    public string Ruta { get; set; } = "";
    public bool CopiaEnUsb { get; set; }
}
