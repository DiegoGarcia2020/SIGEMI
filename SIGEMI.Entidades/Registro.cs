namespace SIGEMI.Entidades;

/// <summary>Escribe los errores en un archivo de texto para poder investigarlos (A13, E50).</summary>
public static class Registro
{
    public static string Archivo { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "SIGEMI", "errores.log");

    public static void Escribir(string mensaje, Exception? error = null)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Archivo)!);
            File.AppendAllText(Archivo, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {mensaje}{Environment.NewLine}{error}"
                + Environment.NewLine);
        }
        catch (Exception fallo) when (fallo is IOException or UnauthorizedAccessException)
        {
            // Si no se puede escribir el registro, el programa debe seguir: la venta no depende de este archivo.
        }
    }
}
