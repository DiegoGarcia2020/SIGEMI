using SIGEMI.Entidades;

namespace SIGEMI.Negocio;

/// <summary>Comprobaciones que repiten varios servicios (A13, E43).</summary>
internal static class Validacion
{
    /// <summary>Quita los espacios de los extremos y exige que haya texto y que no pase del máximo.</summary>
    public static string Texto(string? valor, string campo, int maximo)
    {
        string texto = valor?.Trim() ?? "";
        if (texto.Length == 0)
        {
            throw new ReglaNegocioException($"Escriba {campo}.");
        }
        if (texto.Length > maximo)
        {
            throw new ReglaNegocioException($"El máximo para {campo} es de {maximo} caracteres.");
        }
        return texto;
    }

    /// <summary>Como Texto, pero un valor vacío se guarda como nulo.</summary>
    public static string? TextoOpcional(string? valor, string campo, int maximo) =>
        string.IsNullOrWhiteSpace(valor) ? null : Texto(valor, campo, maximo);

    public static void Cantidad(int cantidad)
    {
        if (cantidad <= 0)
        {
            throw new ReglaNegocioException("La cantidad debe ser mayor que 0.");
        }
    }

    public static void Monto(decimal monto, string campo)
    {
        if (monto < 0m)
        {
            throw new ReglaNegocioException($"El valor de {campo} no puede ser negativo.");
        }
    }

    public static void Periodo(DateOnly desde, DateOnly hasta)
    {
        if (desde > hasta)
        {
            throw new ReglaNegocioException("Período no válido: la fecha inicial es posterior a la final.");
        }
    }
}
