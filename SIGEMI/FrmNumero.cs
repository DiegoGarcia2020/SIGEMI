namespace SIGEMI;

/// <summary>Ventana auxiliar que pide un monto o una cantidad.</summary>
public partial class FrmNumero : Form
{
    public FrmNumero(string titulo, string pregunta, int decimales, decimal inicial)
    {
        InitializeComponent();
        Estilo.Aplicar(this, btnContinuar);
        Text = titulo;
        lblEtiqueta.Text = pregunta;
        nudValor.DecimalPlaces = decimales;
        nudValor.Value = inicial;
    }

    public decimal Valor => nudValor.Value;
}
