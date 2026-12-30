namespace SIGEMI.Entidades;

/// <summary>Categoría de productos.</summary>
public class Categoria
{
    public int IdCategoria { get; set; }
    public string NombreCategoria { get; set; } = "";
    public bool Activo { get; set; } = true;
}
