using System.Text;

namespace SIGEMI.Entidades;

/// <summary>Persona que usa el sistema.</summary>
public class Usuario
{
    private const int LargoMinimo = 8;
    private const int BytesMaximos = 72;
    private const int CostoDeBCrypt = 12;

    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = "";
    public string NombreCompleto { get; set; } = "";
    public string ContrasenaHash { get; set; } = "";
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; }
    public DateTime? UltimoAcceso { get; set; }
    public Rol Rol { get; set; } = new();

    public bool EsAdministrador() => Rol.NombreRol == NombreRol.ADMINISTRADOR;

    /// <summary>Cifra la contraseña con BCrypt (RNF-09).</summary>
    public void EstablecerContrasena(string contrasena)
    {
        // BCrypt solo usa los primeros 72 bytes: una clave más larga quedaría cortada sin avisar.
        if (contrasena.Trim().Length < LargoMinimo || Encoding.UTF8.GetByteCount(contrasena) > BytesMaximos)
        {
            throw new ReglaNegocioException("La contraseña debe tener entre 8 y 72 caracteres.");
        }
        ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(contrasena, CostoDeBCrypt);
    }

    public bool VerificarContrasena(string contrasena) => BCrypt.Net.BCrypt.Verify(contrasena, ContrasenaHash);
}
