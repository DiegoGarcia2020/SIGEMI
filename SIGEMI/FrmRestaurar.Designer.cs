namespace SIGEMI;

partial class FrmRestaurar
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
        lblExplicacion = new Label();
        dgvRespaldos = new DataGridView();
        btnRestaurar = new Button();
        btnCancelar = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvRespaldos).BeginInit();
        SuspendLayout();
        //
        // lblExplicacion
        //
        lblExplicacion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblExplicacion.Location = new Point(20, 14);
        lblExplicacion.Name = "lblExplicacion";
        lblExplicacion.Size = new Size(640, 52);
        lblExplicacion.TabIndex = 0;
        lblExplicacion.Text = "Elija el respaldo. Los datos registrados después de esa fecha se perderán. Antes de restaurar se guarda el estado actual.";
        //
        // dgvRespaldos
        //
        dgvRespaldos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvRespaldos.Location = new Point(20, 74);
        dgvRespaldos.Name = "dgvRespaldos";
        dgvRespaldos.Size = new Size(640, 286);
        dgvRespaldos.TabIndex = 1;
        //
        // btnRestaurar
        //
        btnRestaurar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnRestaurar.Location = new Point(400, 372);
        btnRestaurar.Name = "btnRestaurar";
        btnRestaurar.Size = new Size(150, 44);
        btnRestaurar.TabIndex = 2;
        btnRestaurar.Text = "Restaurar";
        btnRestaurar.Click += btnRestaurar_Click;
        //
        // btnCancelar
        //
        btnCancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancelar.Location = new Point(560, 372);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(100, 44);
        btnCancelar.TabIndex = 3;
        btnCancelar.Text = "Cancelar";
        btnCancelar.DialogResult = DialogResult.Cancel;
        //
        // FrmRestaurar
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(680, 430);
        Controls.Add(btnCancelar);
        Controls.Add(btnRestaurar);
        Controls.Add(dgvRespaldos);
        Controls.Add(lblExplicacion);
        CancelButton = btnCancelar;
        Font = new Font("Segoe UI", 10.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        Name = "FrmRestaurar";
        Text = "Restaurar un respaldo";
        ((System.ComponentModel.ISupportInitialize)dgvRespaldos).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblExplicacion;
    private DataGridView dgvRespaldos;
    private Button btnRestaurar;
    private Button btnCancelar;
}
