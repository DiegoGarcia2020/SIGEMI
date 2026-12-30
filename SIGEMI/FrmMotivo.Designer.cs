namespace SIGEMI;

partial class FrmMotivo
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
        txtMotivo = new TextBox();
        btnContinuar = new Button();
        btnCancelar = new Button();
        SuspendLayout();
        //
        // lblEtiqueta
        //
        lblEtiqueta.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblEtiqueta.Location = new Point(24, 18);
        lblEtiqueta.Name = "lblEtiqueta";
        lblEtiqueta.Size = new Size(402, 48);
        lblEtiqueta.TabIndex = 0;
        //
        // txtMotivo
        //
        txtMotivo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtMotivo.Location = new Point(24, 72);
        txtMotivo.Name = "txtMotivo";
        txtMotivo.Size = new Size(402, 90);
        txtMotivo.TabIndex = 1;
        txtMotivo.MaxLength = 200;
        txtMotivo.Multiline = true;
        //
        // btnContinuar
        //
        btnContinuar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnContinuar.Location = new Point(206, 186);
        btnContinuar.Name = "btnContinuar";
        btnContinuar.Size = new Size(120, 44);
        btnContinuar.TabIndex = 2;
        btnContinuar.Text = "Continuar";
        btnContinuar.Click += btnContinuar_Click;
        //
        // btnCancelar
        //
        btnCancelar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnCancelar.Location = new Point(336, 186);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(90, 44);
        btnCancelar.TabIndex = 3;
        btnCancelar.Text = "Cancelar";
        btnCancelar.DialogResult = DialogResult.Cancel;
        //
        // FrmMotivo
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(450, 250);
        Controls.Add(btnCancelar);
        Controls.Add(btnContinuar);
        Controls.Add(txtMotivo);
        Controls.Add(lblEtiqueta);
        AcceptButton = btnContinuar;
        CancelButton = btnCancelar;
        Font = new Font("Segoe UI", 10.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        Name = "FrmMotivo";
        Text = "Motivo";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblEtiqueta;
    private TextBox txtMotivo;
    private Button btnContinuar;
    private Button btnCancelar;
}
