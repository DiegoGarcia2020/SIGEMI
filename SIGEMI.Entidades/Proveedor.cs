namespace SIGEMI.Entidades;

/// <summary>Proveedor de mercadería.</summary>
public class Proveedor
{
    public int IdProveedor { get; set; }
    public string NombreProveedor { get; set; } = "";
    public string? Telefono { get; set; }
    public string? Ruc { get; set; }
    public bool Activo { get; set; } = true;
}
