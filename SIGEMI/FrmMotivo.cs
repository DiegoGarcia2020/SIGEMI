namespace SIGEMI;

/// <summary>Ventana auxiliar que pide un motivo obligatorio.</summary>
public partial class FrmMotivo : Form
{
    public FrmMotivo(string pregunta)
    {
        InitializeComponent();
        Estilo.Aplicar(this, btnContinuar);
        lblEtiqueta.Text = pregunta;
    }

    public string Motivo => txtMotivo.Text.Trim();

    private void btnContinuar_Click(object? sender, EventArgs e)
    {
        if (Motivo.Length == 0)
        {
            Dialogos.Avisar("Escriba el motivo.");
            txtMotivo.Focus();
            return;
        }
        DialogResult = DialogResult.OK;
    }
}
