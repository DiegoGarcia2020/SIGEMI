namespace SIGEMI;

partial class FrmUsuarios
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
        dgvUsuarios = new DataGridView();
        lblEdicion = new Label();
        lblNombreUsuario = new Label();
        txtNombreUsuario = new TextBox();
        lblNombreCompleto = new Label();
        txtNombreCompleto = new TextBox();
        lblRol = new Label();
        cboRol = new ComboBox();
        btnGuardar = new Button();
        btnNuevo = new Button();
        btnContrasena = new Button();
        btnDesactivar = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
        SuspendLayout();
        //
        // lblTitulo
        //
        lblTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTitulo.Location = new Point(20, 14);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(600, 38);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "Usuarios";
        //
        // dgvUsuarios
        //
        dgvUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvUsuarios.Location = new Point(20, 62);
        dgvUsuarios.Name = "dgvUsuarios";
        dgvUsuarios.Size = new Size(600, 598);
        dgvUsuarios.TabIndex = 1;
        dgvUsuarios.SelectionChanged += dgvUsuarios_SelectionChanged;
        //
        // lblEdicion
        //
        lblEdicion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblEdicion.Location = new Point(640, 62);
        lblEdicion.Name = "lblEdicion";
        lblEdicion.Size = new Size(340, 30);
        lblEdicion.TabIndex = 2;
        lblEdicion.Text = "Usuario nuevo";
        //
        // lblNombreUsuario
        //
        lblNombreUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblNombreUsuario.Location = new Point(640, 100);
        lblNombreUsuario.Name = "lblNombreUsuario";
        lblNombreUsuario.Size = new Size(340, 24);
        lblNombreUsuario.TabIndex = 3;
        lblNombreUsuario.Text = "&Nombre de usuario";
        //
        // txtNombreUsuario
        //
        txtNombreUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        txtNombreUsuario.Location = new Point(640, 126);
        txtNombreUsuario.Name = "txtNombreUsuario";
        txtNombreUsuario.Size = new Size(340, 30);
        txtNombreUsuario.TabIndex = 4;
        txtNombreUsuario.MaxLength = 30;
        //
        // lblNombreCompleto
        //
        lblNombreCompleto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblNombreCompleto.Location = new Point(640, 166);
        lblNombreCompleto.Name = "lblNombreCompleto";
        lblNombreCompleto.Size = new Size(340, 24);
        lblNombreCompleto.TabIndex = 5;
        lblNombreCompleto.Text = "Nombre &completo";
        //
        // txtNombreCompleto
        //
        txtNombreCompleto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        txtNombreCompleto.Location = new Point(640, 192);
        txtNombreCompleto.Name = "txtNombreCompleto";
        txtNombreCompleto.Size = new Size(340, 30);
        txtNombreCompleto.TabIndex = 6;
        txtNombreCompleto.MaxLength = 100;
        //
        // lblRol
        //
        lblRol.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblRol.Location = new Point(640, 232);
        lblRol.Name = "lblRol";
        lblRol.Size = new Size(340, 24);
        lblRol.TabIndex = 7;
        lblRol.Text = "&Rol";
        //
        // cboRol
        //
        cboRol.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cboRol.Location = new Point(640, 258);
        cboRol.Name = "cboRol";
        cboRol.Size = new Size(340, 30);
        cboRol.TabIndex = 8;
        cboRol.DropDownStyle = ComboBoxStyle.DropDownList;
        //
        // btnGuardar
        //
        btnGuardar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnGuardar.Location = new Point(640, 308);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(165, 46);
        btnGuardar.TabIndex = 9;
        btnGuardar.Text = "&Guardar";
        btnGuardar.Click += btnGuardar_Click;
        //
        // btnNuevo
        //
        btnNuevo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnNuevo.Location = new Point(815, 308);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(165, 46);
        btnNuevo.TabIndex = 10;
        btnNuevo.Text = "&Usuario nuevo";
        btnNuevo.Click += btnNuevo_Click;
        //
        // btnContrasena
        //
        btnContrasena.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnContrasena.Location = new Point(640, 364);
        btnContrasena.Name = "btnContrasena";
        btnContrasena.Size = new Size(340, 42);
        btnContrasena.TabIndex = 11;
        btnContrasena.Text = "Cambiar c&ontraseña";
        btnContrasena.Click += btnContrasena_Click;
        //
        // btnDesactivar
        //
        btnDesactivar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDesactivar.Location = new Point(640, 414);
        btnDesactivar.Name = "btnDesactivar";
        btnDesactivar.Size = new Size(340, 42);
        btnDesactivar.TabIndex = 12;
        btnDesactivar.Text = "&Desactivar";
        btnDesactivar.Click += btnDesactivar_Click;
        //
        // FrmUsuarios
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1000, 680);
        Controls.Add(btnDesactivar);
        Controls.Add(btnContrasena);
        Controls.Add(btnNuevo);
        Controls.Add(btnGuardar);
        Controls.Add(cboRol);
        Controls.Add(lblRol);
        Controls.Add(txtNombreCompleto);
        Controls.Add(lblNombreCompleto);
        Controls.Add(txtNombreUsuario);
        Controls.Add(lblNombreUsuario);
        Controls.Add(lblEdicion);
        Controls.Add(dgvUsuarios);
        Controls.Add(lblTitulo);
        Font = new Font("Segoe UI", 10.5F);
        Name = "FrmUsuarios";
        Text = "Usuarios";
        ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitulo;
    private DataGridView dgvUsuarios;
    private Label lblEdicion;
    private Label lblNombreUsuario;
    private TextBox txtNombreUsuario;
    private Label lblNombreCompleto;
    private TextBox txtNombreCompleto;
    private Label lblRol;
    private ComboBox cboRol;
    private Button btnGuardar;
    private Button btnNuevo;
    private Button btnContrasena;
    private Button btnDesactivar;
}
