using SIGEMI.Entidades;
using SIGEMI.Negocio;

namespace SIGEMI;

/// <summary>Inicio de sesión (módulo 14.1, RF-01).</summary>
public partial class FrmLogin : Form
{
    private readonly AccesoService _accesoService;

    public FrmLogin(SesionActual sesion)
    {
        InitializeComponent();
        Estilo.Aplicar(this, btnIngresar);
        Estilo.Tamano(lblTitulo, 26F);
        lblTitulo.ForeColor = Estilo.Verde;
        lblMensaje.ForeColor = Estilo.Error;
        _accesoService = new AccesoService(sesion);
    }

    private void FrmLogin_Shown(object? sender, EventArgs e) => Dialogos.Intentar(CrearAdministradorInicial);

    private void btnIngresar_Click(object? sender, EventArgs e) => Ingresar();

    private void CrearAdministradorInicial()
    {
        if (_accesoService.HayAdministrador())
        {
            return;
        }
        string? contrasena = Dialogos.PedirContrasena("Primer uso de SIGEMI",
            "Cree la contraseña del Administrador. Su usuario será «admin». Guárdela en un lugar seguro.");
        if (contrasena is not null)
        {
            _accesoService.CrearPrimerAdministrador(contrasena);
            txtUsuario.Text = "admin";
            txtContrasena.Focus();
        }
    }

    private void Ingresar()
    {
        lblMensaje.Text = "";
        Cursor = Cursors.WaitCursor;
        try
        {
            _accesoService.IniciarSesion(txtUsuario.Text, txtContrasena.Text);
            DialogResult = DialogResult.OK;
        }
        catch (ReglaNegocioException error)
        {
            lblMensaje.Text = error.Message;
            txtContrasena.Clear();
            txtContrasena.Focus();
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }
}
