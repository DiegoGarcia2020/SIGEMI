namespace SIGEMI;

/// <summary>Colores y formato comunes de todas las pantallas (A13, E27).</summary>
internal static class Estilo
{
    public static Color Verde { get; } = ColorTranslator.FromHtml("#0F5B3E");
    public static Color VerdeClaro { get; } = ColorTranslator.FromHtml("#DCEEE4");
    public static Color Amarillo { get; } = ColorTranslator.FromHtml("#FFDF5A");
    public static Color Texto { get; } = ColorTranslator.FromHtml("#17211C");
    public static Color Fondo { get; } = ColorTranslator.FromHtml("#F1F4F2");
    public static Color Aviso { get; } = ColorTranslator.FromHtml("#8A4300");
    public static Color Error { get; } = ColorTranslator.FromHtml("#B3261E");

    /// <summary>Da el formato común al formulario. Los botones principales van en verde.</summary>
    public static void Aplicar(Form formulario, params Button[] principales)
    {
        formulario.BackColor = Color.White;
        formulario.ForeColor = Texto;
        AplicarControles(formulario);
        foreach (Button boton in principales)
        {
            boton.Font = new Font(formulario.Font, FontStyle.Bold);
            boton.ForeColor = Color.White;
            boton.EnabledChanged += (_, _) => PintarPrincipal(boton);
            PintarPrincipal(boton);
        }
    }

    public static void Titulo(Label etiqueta) => Tamano(etiqueta, 16F);

    public static void Tamano(Label etiqueta, float tamano) =>
        etiqueta.Font = new Font("Segoe UI", tamano, FontStyle.Bold);

    /// <summary>El dinero más importante de la pantalla, como una etiqueta de precio.</summary>
    public static void Etiqueta(Label etiqueta, float tamano)
    {
        Tamano(etiqueta, tamano);
        etiqueta.BackColor = Amarillo;
        etiqueta.TextAlign = ContentAlignment.MiddleRight;
        etiqueta.Padding = new Padding(8, 0, 8, 0);
    }

    // Un botón principal deshabilitado se ve gris: sobre verde, su texto no se podría leer
    private static void PintarPrincipal(Button boton) => boton.BackColor = boton.Enabled ? Verde : Fondo;

    private static void AplicarControles(Control padre)
    {
        foreach (Control control in padre.Controls)
        {
            switch (control)
            {
                case Button boton:
                    boton.FlatStyle = FlatStyle.Flat;
                    boton.FlatAppearance.BorderColor = Verde;
                    boton.BackColor = Color.White;
                    boton.ForeColor = Verde;
                    boton.UseVisualStyleBackColor = false;
                    break;
                case DataGridView tabla:
                    Tabla(tabla);
                    break;
                case NumericUpDown numero:
                    Numero(numero);
                    break;
                case TabPage pagina:
                    pagina.BackColor = Color.White;
                    break;
            }
            AplicarControles(control);
        }
    }

    private static void Tabla(DataGridView tabla)
    {
        tabla.ReadOnly = true;
        tabla.AllowUserToAddRows = false;
        tabla.AllowUserToDeleteRows = false;
        tabla.AllowUserToResizeRows = false;
        tabla.RowHeadersVisible = false;
        tabla.MultiSelect = false;
        tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        tabla.BackgroundColor = Color.White;
        tabla.BorderStyle = BorderStyle.FixedSingle;
        tabla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        tabla.EnableHeadersVisualStyles = false;
        tabla.ColumnHeadersDefaultCellStyle.BackColor = Fondo;
        tabla.ColumnHeadersDefaultCellStyle.SelectionBackColor = Fondo;
        tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        tabla.ColumnHeadersHeight = 34;
        tabla.RowTemplate.Height = 30;
        tabla.DefaultCellStyle.SelectionBackColor = VerdeClaro;
        tabla.DefaultCellStyle.SelectionForeColor = Texto;
        tabla.StandardTab = true;
    }

    private static void Numero(NumericUpDown numero)
    {
        // El punto del teclado numérico debe servir de coma decimal: si no, 5.50 se leería como 550
        numero.KeyPress += (_, e) =>
        {
            if (e.KeyChar == '.')
            {
                e.KeyChar = ',';
            }
        };
        numero.Enter += (_, _) => numero.Select(0, numero.Text.Length);
    }
}
