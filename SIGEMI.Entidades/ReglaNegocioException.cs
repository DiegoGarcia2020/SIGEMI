namespace SIGEMI.Entidades;

/// <summary>Error con un mensaje para el usuario. La causa conserva el detalle técnico.</summary>
public class ReglaNegocioException(string mensaje, Exception? causa = null) : Exception(mensaje, causa);
