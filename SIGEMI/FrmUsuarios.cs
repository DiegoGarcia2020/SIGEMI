using SIGEMI.Entidades;
using SIGEMI.Negocio;

namespace SIGEMI;

/// <summary>Gestión de usuarios (módulo 14.3, RF-04).</summary>
public partial class FrmUsuarios : Form
{
    private readonly UsuarioService _usuarioService;
    private Usuario? _usuario;

    public FrmUsuarios(SesionActual sesion)
    {
        InitializeComponent();
        Estilo.Aplicar(this, btnGuardar);
        Estilo.Titulo(lblTitulo);
        Estilo.Tamano(lblEdicion, 12F);
        cboRol.Items.AddRange(["Cajero", "Administrador"]);
        _usuarioService = new UsuarioService(sesion);
        CargarUsuarios();
        Tablas.Quitar(dgvUsuarios);
        Editar(null);
    }

    private void dgvUsuarios_SelectionChanged(object? sender, EventArgs e) =>
        Editar(Tablas.Elegido<Usuario>(dgvUsuarios));

    private void btnGuardar_Click(object? sender, EventArgs e) => Guardar();

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        Tablas.Quitar(dgvUsuarios);
        Editar(null);
        txtNombreUsuario.Focus();
    }

    private void btnContrasena_Click(object? sender, EventArgs e) => CambiarContrasena();

    private void btnDesactivar_Click(object? sender, EventArgs e) => Desactivar();

    private void CargarUsuarios() => Tablas.Mostrar(dgvUsuarios, _usuarioService.Listar(),
        new("Usuario", 25, u => u.NombreUsuario),
        new("Nombre", 40, u => u.NombreCompleto),
        new("Rol", 22, u => u.EsAdministrador() ? "Administrador" : "Cajero"),
        new("Estado", 18, u => u.Activo ? "Activo" : "Desactivado"),
        new("Último acceso", 28, u => u.UltimoAcceso));

    private void Editar(Usuario? usuario)
    {
        _usuario = usuario;
        lblEdicion.Text = usuario is null ? "Usuario nuevo" : "Editar usuario";
        txtNombreUsuario.Text = usuario?.NombreUsuario;
        txtNombreUsuario.Enabled = usuario is null;
        txtNombreCompleto.Text = usuario?.NombreCompleto;
        cboRol.SelectedIndex = usuario?.EsAdministrador() == true ? 1 : 0;
        btnContrasena.Enabled = usuario is not null;
        btnDesactivar.Enabled = usuario?.Activo == true;
    }

    private void Guardar()
    {
        NombreRol rol = cboRol.SelectedIndex == 1 ? NombreRol.ADMINISTRADOR : NombreRol.CAJERO;
        Dialogos.Intentar(() =>
        {
            if (_usuario is not null)
            {
                _usuarioService.Actualizar(_usuario.IdUsuario, txtNombreCompleto.Text, rol);
            }
            else if (Dialogos.PedirContrasena("Contraseña inicial", $"Contraseña para {txtNombreUsuario.Text}.")
                is string contrasena)
            {
                _usuarioService.Crear(txtNombreUsuario.Text, txtNombreCompleto.Text, rol, contrasena);
            }
            else
            {
                return;
            }
            CargarUsuarios();
            Tablas.Quitar(dgvUsuarios);
            Editar(null);
        });
    }

    private void CambiarContrasena()
    {
        if (_usuario is not Usuario usuario || Dialogos.PedirContrasena("Cambiar contraseña",
            $"Contraseña nueva para {usuario.NombreCompleto}.") is not string contrasena)
        {
            return;
        }
        if (Dialogos.Intentar(() => _usuarioService.CambiarContrasena(usuario.IdUsuario, contrasena)))
        {
            Dialogos.Informar("La contraseña se cambió.");
        }
    }

    private void Desactivar()
    {
        if (_usuario is Usuario usuario
            && Dialogos.Confirmar($"¿Desactivar a {usuario.NombreCompleto}? No podrá iniciar sesión."))
        {
            Dialogos.Intentar(() =>
            {
                _usuarioService.Desactivar(usuario.IdUsuario);
                CargarUsuarios();
            });
        }
    }
}
