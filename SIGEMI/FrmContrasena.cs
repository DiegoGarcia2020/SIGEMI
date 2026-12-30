namespace SIGEMI;

/// <summary>Ventana auxiliar que pide una contraseña nueva dos veces.</summary>
public partial class FrmContrasena : Form
{
    public FrmContrasena(string titulo, string explicacion)
    {
        InitializeComponent();
        Estilo.Aplicar(this, btnGuardar);
        Text = titulo;
        lblExplicacion.Text = explicacion;
        lblMensaje.ForeColor = Estilo.Error;
    }

    public string Contrasena => txtNueva.Text;

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (txtNueva.Text.Length < 8)
        {
            lblMensaje.Text = "Use 8 caracteres o más.";
            txtNueva.Focus();
        }
        else if (txtNueva.Text != txtRepetir.Text)
        {
            lblMensaje.Text = "Las dos contraseñas no son iguales.";
            txtRepetir.Focus();
        }
        else
        {
            DialogResult = DialogResult.OK;
        }
    }
}
