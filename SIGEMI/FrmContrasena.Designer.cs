namespace SIGEMI;

partial class FrmContrasena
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
        lblNueva = new Label();
        txtNueva = new TextBox();
        lblRepetir = new Label();
        txtRepetir = new TextBox();
        lblMensaje = new Label();
        btnGuardar = new Button();
        btnCancelar = new Button();
        SuspendLayout();
        //
        // lblExplicacion
        //
        lblExplicacion.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblExplicacion.Location = new Point(24, 18);
        lblExplicacion.Name = "lblExplicacion";
        lblExplicacion.Size = new Size(382, 66);
        lblExplicacion.TabIndex = 0;
        //
        // lblNueva
        //
        lblNueva.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblNueva.Location = new Point(24, 90);
        lblNueva.Name = "lblNueva";
        lblNueva.Size = new Size(382, 24);
        lblNueva.TabIndex = 1;
        lblNueva.Text = "&Contraseña nueva (8 caracteres o más)";
        //
        // txtNueva
        //
        txtNueva.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtNueva.Location = new Point(24, 116);
        txtNueva.Name = "txtNueva";
        txtNueva.Size = new Size(382, 30);
        txtNueva.TabIndex = 2;
        txtNueva.MaxLength = 72;
        txtNueva.UseSystemPasswordChar = true;
        //
        // lblRepetir
        //
        lblRepetir.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblRepetir.Location = new Point(24, 156);
        lblRepetir.Name = "lblRepetir";
        lblRepetir.Size = new Size(382, 24);
        lblRepetir.TabIndex = 3;
        lblRepetir.Text = "&Repita la contraseña";
        //
        // txtRepetir
        //
        txtRepetir.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtRepetir.Location = new Point(24, 182);
        txtRepetir.Name = "txtRepetir";
        txtRepetir.Size = new Size(382, 30);
        txtRepetir.TabIndex = 4;
        txtRepetir.MaxLength = 72;
        txtRepetir.UseSystemPasswordChar = true;
        //
        // lblMensaje
        //
        lblMensaje.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblMensaje.Location = new Point(24, 220);
        lblMensaje.Name = "lblMensaje";
        lblMensaje.Size = new Size(382, 26);
        lblMensaje.TabIndex = 5;
        //
        // btnGuardar
        //
        btnGuardar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnGuardar.Location = new Point(146, 264);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(160, 44);
        btnGuardar.TabIndex = 6;
        btnGuardar.Text = "Guardar contraseña";
        btnGuardar.Click += btnGuardar_Click;
        //
        // btnCancelar
        //
        btnCancelar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnCancelar.Location = new Point(316, 264);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(90, 44);
        btnCancelar.TabIndex = 7;
        btnCancelar.Text = "Cancelar";
        btnCancelar.DialogResult = DialogResult.Cancel;
        //
        // FrmContrasena
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(430, 330);
        Controls.Add(btnCancelar);
        Controls.Add(btnGuardar);
        Controls.Add(lblMensaje);
        Controls.Add(txtRepetir);
        Controls.Add(lblRepetir);
        Controls.Add(txtNueva);
        Controls.Add(lblNueva);
        Controls.Add(lblExplicacion);
        AcceptButton = btnGuardar;
        CancelButton = btnCancelar;
        Font = new Font("Segoe UI", 10.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        Name = "FrmContrasena";
        Text = "Contraseña";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblExplicacion;
    private Label lblNueva;
    private TextBox txtNueva;
    private Label lblRepetir;
    private TextBox txtRepetir;
    private Label lblMensaje;
    private Button btnGuardar;
    private Button btnCancelar;
}
