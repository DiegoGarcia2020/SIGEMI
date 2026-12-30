namespace SIGEMI;

partial class FrmLogin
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
        lblSubtitulo = new Label();
        lblUsuario = new Label();
        txtUsuario = new TextBox();
        lblContrasena = new Label();
        txtContrasena = new TextBox();
        lblMensaje = new Label();
        btnIngresar = new Button();
        SuspendLayout();
        //
        // lblTitulo
        //
        lblTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTitulo.Location = new Point(30, 28);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(360, 52);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "SIGEMI";
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblSubtitulo
        //
        lblSubtitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSubtitulo.Location = new Point(30, 80);
        lblSubtitulo.Name = "lblSubtitulo";
        lblSubtitulo.Size = new Size(360, 26);
        lblSubtitulo.TabIndex = 1;
        lblSubtitulo.Text = "Ventas e inventario del minimarket";
        lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblUsuario
        //
        lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblUsuario.Location = new Point(50, 130);
        lblUsuario.Name = "lblUsuario";
        lblUsuario.Size = new Size(320, 24);
        lblUsuario.TabIndex = 2;
        lblUsuario.Text = "&Usuario";
        //
        // txtUsuario
        //
        txtUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtUsuario.Location = new Point(50, 156);
        txtUsuario.Name = "txtUsuario";
        txtUsuario.Size = new Size(320, 30);
        txtUsuario.TabIndex = 3;
        txtUsuario.MaxLength = 30;
        //
        // lblContrasena
        //
        lblContrasena.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblContrasena.Location = new Point(50, 200);
        lblContrasena.Name = "lblContrasena";
        lblContrasena.Size = new Size(320, 24);
        lblContrasena.TabIndex = 4;
        lblContrasena.Text = "&Contraseña";
        //
        // txtContrasena
        //
        txtContrasena.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtContrasena.Location = new Point(50, 226);
        txtContrasena.Name = "txtContrasena";
        txtContrasena.Size = new Size(320, 30);
        txtContrasena.TabIndex = 5;
        txtContrasena.MaxLength = 72;
        txtContrasena.UseSystemPasswordChar = true;
        //
        // lblMensaje
        //
        lblMensaje.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblMensaje.Location = new Point(50, 268);
        lblMensaje.Name = "lblMensaje";
        lblMensaje.Size = new Size(320, 56);
        lblMensaje.TabIndex = 6;
        //
        // btnIngresar
        //
        btnIngresar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnIngresar.Location = new Point(50, 332);
        btnIngresar.Name = "btnIngresar";
        btnIngresar.Size = new Size(320, 50);
        btnIngresar.TabIndex = 7;
        btnIngresar.Text = "Ingresar";
        btnIngresar.Click += btnIngresar_Click;
        //
        // FrmLogin
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(420, 440);
        Controls.Add(btnIngresar);
        Controls.Add(lblMensaje);
        Controls.Add(txtContrasena);
        Controls.Add(lblContrasena);
        Controls.Add(txtUsuario);
        Controls.Add(lblUsuario);
        Controls.Add(lblSubtitulo);
        Controls.Add(lblTitulo);
        AcceptButton = btnIngresar;
        Font = new Font("Segoe UI", 10.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        Name = "FrmLogin";
        Text = "SIGEMI - Iniciar sesión";
        Shown += FrmLogin_Shown;
        ShowInTaskbar = true;
        StartPosition = FormStartPosition.CenterScreen;
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitulo;
    private Label lblSubtitulo;
    private Label lblUsuario;
    private TextBox txtUsuario;
    private Label lblContrasena;
    private TextBox txtContrasena;
    private Label lblMensaje;
    private Button btnIngresar;
}
