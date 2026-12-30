namespace SIGEMI;

partial class FrmNumero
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
        lblEtiqueta = new Label();
        nudValor = new NumericUpDown();
        btnContinuar = new Button();
        btnCancelar = new Button();
        ((System.ComponentModel.ISupportInitialize)nudValor).BeginInit();
        SuspendLayout();
        //
        // lblEtiqueta
        //
        lblEtiqueta.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblEtiqueta.Location = new Point(24, 18);
        lblEtiqueta.Name = "lblEtiqueta";
        lblEtiqueta.Size = new Size(352, 48);
        lblEtiqueta.TabIndex = 0;
        //
        // nudValor
        //
        nudValor.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        nudValor.Location = new Point(24, 72);
        nudValor.Name = "nudValor";
        nudValor.Size = new Size(180, 34);
        nudValor.TabIndex = 1;
        nudValor.DecimalPlaces = 2;
        nudValor.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
        nudValor.TextAlign = HorizontalAlignment.Right;
        nudValor.ThousandsSeparator = true;
        //
        // btnContinuar
        //
        btnContinuar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnContinuar.Location = new Point(156, 136);
        btnContinuar.Name = "btnContinuar";
        btnContinuar.Size = new Size(120, 44);
        btnContinuar.TabIndex = 2;
        btnContinuar.Text = "Continuar";
        btnContinuar.DialogResult = DialogResult.OK;
        //
        // btnCancelar
        //
        btnCancelar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnCancelar.Location = new Point(286, 136);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(90, 44);
        btnCancelar.TabIndex = 3;
        btnCancelar.Text = "Cancelar";
        btnCancelar.DialogResult = DialogResult.Cancel;
        //
        // FrmNumero
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(400, 200);
        Controls.Add(btnCancelar);
        Controls.Add(btnContinuar);
        Controls.Add(nudValor);
        Controls.Add(lblEtiqueta);
        AcceptButton = btnContinuar;
        CancelButton = btnCancelar;
        Font = new Font("Segoe UI", 10.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        Name = "FrmNumero";
        Text = "Valor";
        ((System.ComponentModel.ISupportInitialize)nudValor).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblEtiqueta;
    private NumericUpDown nudValor;
    private Button btnContinuar;
    private Button btnCancelar;
}
