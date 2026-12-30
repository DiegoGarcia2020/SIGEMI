namespace SIGEMI;

partial class FrmBuscarProducto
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
        lblBuscar = new Label();
        txtBuscar = new TextBox();
        btnBuscar = new Button();
        dgvProductos = new DataGridView();
        btnElegir = new Button();
        btnCancelar = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
        SuspendLayout();
        //
        // lblBuscar
        //
        lblBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblBuscar.Location = new Point(20, 16);
        lblBuscar.Name = "lblBuscar";
        lblBuscar.Size = new Size(680, 24);
        lblBuscar.TabIndex = 0;
        lblBuscar.Text = "&Código o parte del nombre";
        //
        // txtBuscar
        //
        txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtBuscar.Location = new Point(20, 42);
        txtBuscar.Name = "txtBuscar";
        txtBuscar.Size = new Size(560, 30);
        txtBuscar.TabIndex = 1;
        txtBuscar.MaxLength = 100;
        //
        // btnBuscar
        //
        btnBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBuscar.Location = new Point(590, 38);
        btnBuscar.Name = "btnBuscar";
        btnBuscar.Size = new Size(110, 38);
        btnBuscar.TabIndex = 2;
        btnBuscar.Text = "Buscar";
        btnBuscar.Click += btnBuscar_Click;
        //
        // dgvProductos
        //
        dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvProductos.Location = new Point(20, 86);
        dgvProductos.Name = "dgvProductos";
        dgvProductos.Size = new Size(680, 306);
        dgvProductos.TabIndex = 3;
        dgvProductos.CellDoubleClick += dgvProductos_CellDoubleClick;
        //
        // btnElegir
        //
        btnElegir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnElegir.Location = new Point(460, 404);
        btnElegir.Name = "btnElegir";
        btnElegir.Size = new Size(130, 44);
        btnElegir.TabIndex = 4;
        btnElegir.Text = "Elegir";
        btnElegir.Click += btnElegir_Click;
        //
        // btnCancelar
        //
        btnCancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancelar.Location = new Point(600, 404);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(100, 44);
        btnCancelar.TabIndex = 5;
        btnCancelar.Text = "Cancelar";
        btnCancelar.DialogResult = DialogResult.Cancel;
        //
        // FrmBuscarProducto
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(720, 460);
        Controls.Add(btnCancelar);
        Controls.Add(btnElegir);
        Controls.Add(dgvProductos);
        Controls.Add(btnBuscar);
        Controls.Add(txtBuscar);
        Controls.Add(lblBuscar);
        CancelButton = btnCancelar;
        Font = new Font("Segoe UI", 10.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        Name = "FrmBuscarProducto";
        Text = "Buscar producto";
        ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblBuscar;
    private TextBox txtBuscar;
    private Button btnBuscar;
    private DataGridView dgvProductos;
    private Button btnElegir;
    private Button btnCancelar;
}
