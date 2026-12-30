using System.ComponentModel;
using System.Diagnostics;
using SIGEMI.Entidades;

namespace SIGEMI;

/// <summary>Avisos, confirmaciones y ventanas auxiliares comunes (RNF-06; A13, E26, E46 y E47).</summary>
internal static class Dialogos
{
    private const string Titulo = "SIGEMI";

    public static void Informar(string mensaje) =>
        MessageBox.Show(mensaje, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Avisar(string mensaje) =>
        MessageBox.Show(mensaje, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    /// <summary>Pregunta con «No» como respuesta inicial.</summary>
    public static bool Confirmar(string pregunta) => MessageBox.Show(pregunta, Titulo, MessageBoxButtons.YesNo,
        MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    /// <summary>Ejecuta una operación de un servicio. Si se rechaza, muestra el motivo y devuelve falso.</summary>
    public static bool Intentar(Action operacion)
    {
        Cursor? anterior = Cursor.Current;
        try
        {
            Cursor.Current = Cursors.WaitCursor;
            operacion();
            return true;
        }
        catch (ReglaNegocioException error)
        {
            Cursor.Current = anterior;
            Avisar(error.Message);
            return false;
        }
        finally
        {
            Cursor.Current = anterior;
        }
    }

    public static string? PedirMotivo(string pregunta)
    {
        using var ventana = new FrmMotivo(pregunta);
        return ventana.ShowDialog() == DialogResult.OK ? ventana.Motivo : null;
    }

    public static string? PedirContrasena(string titulo, string explicacion)
    {
        using var ventana = new FrmContrasena(titulo, explicacion);
        return ventana.ShowDialog() == DialogResult.OK ? ventana.Contrasena : null;
    }

    public static decimal? PedirNumero(string titulo, string pregunta, int decimales, decimal inicial)
    {
        using var ventana = new FrmNumero(titulo, pregunta, decimales, inicial);
        return ventana.ShowDialog() == DialogResult.OK ? ventana.Valor : null;
    }

    /// <summary>Pregunta dónde guardar un PDF, lo guarda y lo abre.</summary>
    public static void GuardarPdf(byte[] contenido, string nombre)
    {
        using var ventana = new SaveFileDialog { Filter = "Documento PDF|*.pdf", FileName = nombre };
        if (ventana.ShowDialog() != DialogResult.OK)
        {
            return;
        }
        try
        {
            File.WriteAllBytes(ventana.FileName, contenido);
            Process.Start(new ProcessStartInfo(ventana.FileName) { UseShellExecute = true })?.Dispose();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            Avisar("No se pudo guardar el PDF. Cierre el archivo si está abierto o elija otra carpeta.");
        }
        catch (Win32Exception)
        {
            Informar("El PDF se guardó, pero no hay un programa para abrirlo.");
        }
    }
}
