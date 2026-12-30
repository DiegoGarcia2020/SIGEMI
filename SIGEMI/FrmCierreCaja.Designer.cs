namespace SIGEMI;

partial class FrmCierreCaja
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitulo = new Label();
        lblMensaje = new Label();
        lblTituloApertura = new Label();
        lblApertura = new Label();
        lblTituloMontoInicial = new Label();
        lblMontoInicial = new Label();
        lblTituloVentasEfectivo = new Label();
        lblVentasEfectivo = new Label();
        lblTituloEsperado = new Label();
        lblEsperado = new Label();
        lblContado = new Label();
        nudContado = new NumericUpDown();
        lblTituloDiferencia = new Label();
        lblDiferencia = new Label();
        btnCerrar = new Button();
        btnComprobante = new Button();
        lblRespaldo = new Label();
        ((System.ComponentModel.ISupportInitialize)nudContado).BeginInit();
        SuspendLayout();
        //
        // lblTitulo
        //
        lblTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTitulo.Location = new Point(20, 14);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(600, 38);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "Cerrar caja";
        //
        // lblMensaje
        //
        lblMensaje.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblMensaje.Location = new Point(20, 56);
        lblMensaje.Name = "lblMensaje";
        lblMensaje.Size = new Size(900, 34);
        lblMensaje.TabIndex = 1;
        //
        // lblTituloApertura
        //
        lblTituloApertura.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTituloApertura.Location = new Point(20, 100);
        lblTituloApertura.Name = "lblTituloApertura";
        lblTituloApertura.Size = new Size(300, 32);
        lblTituloApertura.TabIndex = 2;
        lblTituloApertura.Text = "Apertura";
        lblTituloApertura.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblApertura
        //
        lblApertura.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblApertura.Location = new Point(330, 100);
        lblApertura.Name = "lblApertura";
        lblApertura.Size = new Size(260, 32);
        lblApertura.TabIndex = 3;
        lblApertura.Text = "";
        lblApertura.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblTituloMontoInicial
        //
        lblTituloMontoInicial.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTituloMontoInicial.Location = new Point(20, 136);
        lblTituloMontoInicial.Name = "lblTituloMontoInicial";
        lblTituloMontoInicial.Size = new Size(300, 32);
        lblTituloMontoInicial.TabIndex = 4;
        lblTituloMontoInicial.Text = "Monto inicial";
        lblTituloMontoInicial.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblMontoInicial
        //
        lblMontoInicial.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblMontoInicial.Location = new Point(330, 136);
        lblMontoInicial.Name = "lblMontoInicial";
        lblMontoInicial.Size = new Size(260, 32);
        lblMontoInicial.TabIndex = 5;
        lblMontoInicial.Text = "";
        lblMontoInicial.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblTituloVentasEfectivo
        //
        lblTituloVentasEfectivo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTituloVentasEfectivo.Location = new Point(20, 172);
        lblTituloVentasEfectivo.Name = "lblTituloVentasEfectivo";
        lblTituloVentasEfectivo.Size = new Size(300, 32);
        lblTituloVentasEfectivo.TabIndex = 6;
        lblTituloVentasEfectivo.Text = "Ventas en efectivo";
        lblTituloVentasEfectivo.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblVentasEfectivo
        //
        lblVentasEfectivo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblVentasEfectivo.Location = new Point(330, 172);
        lblVentasEfectivo.Name = "lblVentasEfectivo";
        lblVentasEfectivo.Size = new Size(260, 32);
        lblVentasEfectivo.TabIndex = 7;
        lblVentasEfectivo.Text = "";
        lblVentasEfectivo.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblTituloEsperado
        //
        lblTituloEsperado.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTituloEsperado.Location = new Point(20, 208);
        lblTituloEsperado.Name = "lblTituloEsperado";
        lblTituloEsperado.Size = new Size(300, 32);
        lblTituloEsperado.TabIndex = 8;
        lblTituloEsperado.Text = "Efectivo esperado";
        lblTituloEsperado.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblEsperado
        //
        lblEsperado.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblEsperado.Location = new Point(330, 208);
        lblEsperado.Name = "lblEsperado";
        lblEsperado.Size = new Size(260, 32);
        lblEsperado.TabIndex = 9;
        lblEsperado.Text = "";
        lblEsperado.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblContado
        //
        lblContado.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblContado.Location = new Point(20, 262);
        lblContado.Name = "lblContado";
        lblContado.Size = new Size(300, 32);
        lblContado.TabIndex = 10;
        lblContado.Text = "Efectivo &contado";
        //
        // nudContado
        //
        nudContado.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        nudContado.Location = new Point(330, 258);
        nudContado.Name = "nudContado";
        nudContado.Size = new Size(260, 46);
        nudContado.TabIndex = 11;
        nudContado.DecimalPlaces = 2;
        nudContado.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
        nudContado.TextAlign = HorizontalAlignment.Right;
        nudContado.ThousandsSeparator = true;
        nudContado.ValueChanged += nudContado_ValueChanged;
        //
        // lblTituloDiferencia
        //
        lblTituloDiferencia.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTituloDiferencia.Location = new Point(20, 330);
        lblTituloDiferencia.Name = "lblTituloDiferencia";
        lblTituloDiferencia.Size = new Size(300, 32);
        lblTituloDiferencia.TabIndex = 12;
        lblTituloDiferencia.Text = "Resultado";
        //
        // lblDiferencia
        //
        lblDiferencia.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblDiferencia.Location = new Point(330, 320);
        lblDiferencia.Name = "lblDiferencia";
        lblDiferencia.Size = new Size(260, 64);
        lblDiferencia.TabIndex = 13;
        lblDiferencia.Text = "";
        lblDiferencia.TextAlign = ContentAlignment.MiddleRight;
        //
        // btnCerrar
        //
        btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnCerrar.Location = new Point(330, 404);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(260, 56);
        btnCerrar.TabIndex = 14;
        btnCerrar.Text = "Cerrar caja";
        btnCerrar.Click += btnCerrar_Click;
        //
        // btnComprobante
        //
        btnComprobante.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnComprobante.Location = new Point(330, 470);
        btnComprobante.Name = "btnComprobante";
        btnComprobante.Size = new Size(260, 46);
        btnComprobante.TabIndex = 15;
        btnComprobante.Text = "Guardar comprobante en PDF";
        btnComprobante.Click += btnComprobante_Click;
        //
        // lblRespaldo
        //
        lblRespaldo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblRespaldo.Location = new Point(20, 530);
        lblRespaldo.Name = "lblRespaldo";
        lblRespaldo.Size = new Size(900, 60);
        lblRespaldo.TabIndex = 16;
        //
        // FrmCierreCaja
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1000, 680);
        Controls.Add(lblRespaldo);
        Controls.Add(btnComprobante);
        Controls.Add(btnCerrar);
        Controls.Add(lblDiferencia);
        Controls.Add(lblTituloDiferencia);
        Controls.Add(nudContado);
        Controls.Add(lblContado);
        Controls.Add(lblEsperado);
        Controls.Add(lblTituloEsperado);
        Controls.Add(lblVentasEfectivo);
        Controls.Add(lblTituloVentasEfectivo);
        Controls.Add(lblMontoInicial);
        Controls.Add(lblTituloMontoInicial);
        Controls.Add(lblApertura);
        Controls.Add(lblTituloApertura);
        Controls.Add(lblMensaje);
        Controls.Add(lblTitulo);
        Font = new Font("Segoe UI", 10.5F);
        Name = "FrmCierreCaja";
        Text = "Cerrar caja";
        Load += FrmCierreCaja_Load;
        ((System.ComponentModel.ISupportInitialize)nudContado).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitulo;
    private Label lblMensaje;
    private Label lblTituloApertura;
    private Label lblApertura;
    private Label lblTituloMontoInicial;
    private Label lblMontoInicial;
    private Label lblTituloVentasEfectivo;
    private Label lblVentasEfectivo;
    private Label lblTituloEsperado;
    private Label lblEsperado;
    private Label lblContado;
    private NumericUpDown nudContado;
    private Label lblTituloDiferencia;
    private Label lblDiferencia;
    private Button btnCerrar;
    private Button btnComprobante;
    private Label lblRespaldo;
}
