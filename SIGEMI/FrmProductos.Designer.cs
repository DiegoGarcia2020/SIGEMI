namespace SIGEMI;

partial class FrmProductos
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
        tabContenido = new TabControl();
        tabProductos = new TabPage();
        tabCategorias = new TabPage();
        lblBuscar = new Label();
        txtBuscar = new TextBox();
        dgvProductos = new DataGridView();
        pnlEdicion = new Panel();
        lblEdicion = new Label();
        lblCodigo = new Label();
        txtCodigo = new TextBox();
        lblNombre = new Label();
        txtNombre = new TextBox();
        lblCategoria = new Label();
        cboCategoria = new ComboBox();
        lblCosto = new Label();
        nudCosto = new NumericUpDown();
        lblPrecio = new Label();
        nudPrecio = new NumericUpDown();
        lblStockMinimo = new Label();
        nudStockMinimo = new NumericUpDown();
        lblStock = new Label();
        chkSuelto = new CheckBox();
        lblPaquete = new Label();
        cboPaquete = new ComboBox();
        lblUnidades = new Label();
        nudUnidades = new NumericUpDown();
        btnGuardar = new Button();
        btnNuevo = new Button();
        btnPrecio = new Button();
        btnDesactivar = new Button();
        dgvCategorias = new DataGridView();
        lblCategoriaEdicion = new Label();
        lblNombreCategoria = new Label();
        txtCategoria = new TextBox();
        btnGuardarCategoria = new Button();
        btnNuevaCategoria = new Button();
        btnDesactivarCategoria = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudCosto).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudStockMinimo).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudUnidades).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvCategorias).BeginInit();
        tabContenido.SuspendLayout();
        tabProductos.SuspendLayout();
        tabCategorias.SuspendLayout();
        pnlEdicion.SuspendLayout();
        SuspendLayout();
        //
        // tabContenido
        //
        tabContenido.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabContenido.Location = new Point(10, 10);
        tabContenido.Name = "tabContenido";
        tabContenido.Size = new Size(980, 660);
        tabContenido.TabIndex = 0;
        //
        // tabProductos
        //
        tabProductos.Padding = new Padding(3);
        tabProductos.Name = "tabProductos";
        tabProductos.Size = new Size(972, 622);
        tabProductos.TabIndex = 1;
        tabProductos.Text = "Productos";
        //
        // tabCategorias
        //
        tabCategorias.Padding = new Padding(3);
        tabCategorias.Name = "tabCategorias";
        tabCategorias.Size = new Size(972, 622);
        tabCategorias.TabIndex = 2;
        tabCategorias.Text = "Categorías";
        //
        // lblBuscar
        //
        lblBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblBuscar.Location = new Point(12, 10);
        lblBuscar.Name = "lblBuscar";
        lblBuscar.Size = new Size(400, 24);
        lblBuscar.TabIndex = 3;
        lblBuscar.Text = "&Buscar por código o nombre";
        //
        // txtBuscar
        //
        txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtBuscar.Location = new Point(12, 36);
        txtBuscar.Name = "txtBuscar";
        txtBuscar.Size = new Size(420, 30);
        txtBuscar.TabIndex = 4;
        txtBuscar.MaxLength = 100;
        txtBuscar.TextChanged += txtBuscar_TextChanged;
        //
        // dgvProductos
        //
        dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvProductos.Location = new Point(12, 78);
        dgvProductos.Name = "dgvProductos";
        dgvProductos.Size = new Size(606, 532);
        dgvProductos.TabIndex = 5;
        dgvProductos.SelectionChanged += dgvProductos_SelectionChanged;
        //
        // pnlEdicion
        //
        pnlEdicion.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        pnlEdicion.Location = new Point(630, 6);
        pnlEdicion.Name = "pnlEdicion";
        pnlEdicion.Size = new Size(336, 610);
        pnlEdicion.TabIndex = 6;
        //
        // lblEdicion
        //
        lblEdicion.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblEdicion.Location = new Point(4, 0);
        lblEdicion.Name = "lblEdicion";
        lblEdicion.Size = new Size(328, 28);
        lblEdicion.TabIndex = 7;
        lblEdicion.Text = "Producto nuevo";
        //
        // lblCodigo
        //
        lblCodigo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblCodigo.Location = new Point(4, 30);
        lblCodigo.Name = "lblCodigo";
        lblCodigo.Size = new Size(328, 22);
        lblCodigo.TabIndex = 8;
        lblCodigo.Text = "&Código de barras";
        //
        // txtCodigo
        //
        txtCodigo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtCodigo.Location = new Point(4, 53);
        txtCodigo.Name = "txtCodigo";
        txtCodigo.Size = new Size(328, 30);
        txtCodigo.TabIndex = 9;
        txtCodigo.MaxLength = 30;
        //
        // lblNombre
        //
        lblNombre.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblNombre.Location = new Point(4, 86);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(328, 22);
        lblNombre.TabIndex = 10;
        lblNombre.Text = "&Nombre";
        //
        // txtNombre
        //
        txtNombre.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtNombre.Location = new Point(4, 109);
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(328, 30);
        txtNombre.TabIndex = 11;
        txtNombre.MaxLength = 100;
        //
        // lblCategoria
        //
        lblCategoria.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblCategoria.Location = new Point(4, 142);
        lblCategoria.Name = "lblCategoria";
        lblCategoria.Size = new Size(328, 22);
        lblCategoria.TabIndex = 12;
        lblCategoria.Text = "Ca&tegoría";
        //
        // cboCategoria
        //
        cboCategoria.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        cboCategoria.Location = new Point(4, 165);
        cboCategoria.Name = "cboCategoria";
        cboCategoria.Size = new Size(328, 30);
        cboCategoria.TabIndex = 13;
        cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
        //
        // lblCosto
        //
        lblCosto.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblCosto.Location = new Point(4, 200);
        lblCosto.Name = "lblCosto";
        lblCosto.Size = new Size(158, 22);
        lblCosto.TabIndex = 14;
        lblCosto.Text = "C&osto";
        //
        // nudCosto
        //
        nudCosto.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        nudCosto.Location = new Point(4, 223);
        nudCosto.Name = "nudCosto";
        nudCosto.Size = new Size(158, 30);
        nudCosto.TabIndex = 15;
        nudCosto.DecimalPlaces = 2;
        nudCosto.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
        nudCosto.TextAlign = HorizontalAlignment.Right;
        nudCosto.ThousandsSeparator = true;
        //
        // lblPrecio
        //
        lblPrecio.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblPrecio.Location = new Point(174, 200);
        lblPrecio.Name = "lblPrecio";
        lblPrecio.Size = new Size(158, 22);
        lblPrecio.TabIndex = 16;
        lblPrecio.Text = "&Precio de venta";
        //
        // nudPrecio
        //
        nudPrecio.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        nudPrecio.Location = new Point(174, 223);
        nudPrecio.Name = "nudPrecio";
        nudPrecio.Size = new Size(158, 30);
        nudPrecio.TabIndex = 17;
        nudPrecio.DecimalPlaces = 2;
        nudPrecio.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
        nudPrecio.TextAlign = HorizontalAlignment.Right;
        nudPrecio.ThousandsSeparator = true;
        //
        // lblStockMinimo
        //
        lblStockMinimo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblStockMinimo.Location = new Point(4, 258);
        lblStockMinimo.Name = "lblStockMinimo";
        lblStockMinimo.Size = new Size(158, 22);
        lblStockMinimo.TabIndex = 18;
        lblStockMinimo.Text = "Stock &mínimo";
        //
        // nudStockMinimo
        //
        nudStockMinimo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        nudStockMinimo.Location = new Point(4, 281);
        nudStockMinimo.Name = "nudStockMinimo";
        nudStockMinimo.Size = new Size(158, 30);
        nudStockMinimo.TabIndex = 19;
        nudStockMinimo.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
        nudStockMinimo.TextAlign = HorizontalAlignment.Right;
        nudStockMinimo.Value = new decimal(new int[] { 5, 0, 0, 0 });
        //
        // lblStock
        //
        lblStock.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblStock.Location = new Point(174, 258);
        lblStock.Name = "lblStock";
        lblStock.Size = new Size(158, 53);
        lblStock.TabIndex = 20;
        lblStock.Text = "";
        //
        // chkSuelto
        //
        chkSuelto.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        chkSuelto.Location = new Point(4, 318);
        chkSuelto.Name = "chkSuelto";
        chkSuelto.Size = new Size(328, 28);
        chkSuelto.TabIndex = 21;
        chkSuelto.Text = "Se vende &suelto de un paquete";
        chkSuelto.CheckedChanged += chkSuelto_CheckedChanged;
        //
        // lblPaquete
        //
        lblPaquete.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblPaquete.Location = new Point(4, 348);
        lblPaquete.Name = "lblPaquete";
        lblPaquete.Size = new Size(220, 22);
        lblPaquete.TabIndex = 22;
        lblPaquete.Text = "Paquete";
        //
        // cboPaquete
        //
        cboPaquete.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        cboPaquete.Location = new Point(4, 371);
        cboPaquete.Name = "cboPaquete";
        cboPaquete.Size = new Size(220, 30);
        cboPaquete.TabIndex = 23;
        cboPaquete.DropDownStyle = ComboBoxStyle.DropDownList;
        //
        // lblUnidades
        //
        lblUnidades.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblUnidades.Location = new Point(234, 348);
        lblUnidades.Name = "lblUnidades";
        lblUnidades.Size = new Size(98, 22);
        lblUnidades.TabIndex = 24;
        lblUnidades.Text = "Unidades";
        //
        // nudUnidades
        //
        nudUnidades.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        nudUnidades.Location = new Point(234, 371);
        nudUnidades.Name = "nudUnidades";
        nudUnidades.Size = new Size(98, 30);
        nudUnidades.TabIndex = 25;
        nudUnidades.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
        nudUnidades.TextAlign = HorizontalAlignment.Right;
        //
        // btnGuardar
        //
        btnGuardar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnGuardar.Location = new Point(4, 414);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(158, 46);
        btnGuardar.TabIndex = 26;
        btnGuardar.Text = "&Guardar";
        btnGuardar.Click += btnGuardar_Click;
        //
        // btnNuevo
        //
        btnNuevo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnNuevo.Location = new Point(174, 414);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(158, 46);
        btnNuevo.TabIndex = 27;
        btnNuevo.Text = "Producto n&uevo";
        btnNuevo.Click += btnNuevo_Click;
        //
        // btnPrecio
        //
        btnPrecio.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnPrecio.Location = new Point(4, 468);
        btnPrecio.Name = "btnPrecio";
        btnPrecio.Size = new Size(328, 42);
        btnPrecio.TabIndex = 28;
        btnPrecio.Text = "Cambiar precio";
        btnPrecio.Click += btnPrecio_Click;
        //
        // btnDesactivar
        //
        btnDesactivar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnDesactivar.Location = new Point(4, 518);
        btnDesactivar.Name = "btnDesactivar";
        btnDesactivar.Size = new Size(328, 42);
        btnDesactivar.TabIndex = 29;
        btnDesactivar.Text = "Desactivar";
        btnDesactivar.Click += btnDesactivar_Click;
        //
        // dgvCategorias
        //
        dgvCategorias.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        dgvCategorias.Location = new Point(12, 14);
        dgvCategorias.Name = "dgvCategorias";
        dgvCategorias.Size = new Size(500, 596);
        dgvCategorias.TabIndex = 30;
        dgvCategorias.SelectionChanged += dgvCategorias_SelectionChanged;
        //
        // lblCategoriaEdicion
        //
        lblCategoriaEdicion.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblCategoriaEdicion.Location = new Point(530, 14);
        lblCategoriaEdicion.Name = "lblCategoriaEdicion";
        lblCategoriaEdicion.Size = new Size(400, 28);
        lblCategoriaEdicion.TabIndex = 31;
        lblCategoriaEdicion.Text = "Categoría nueva";
        //
        // lblNombreCategoria
        //
        lblNombreCategoria.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblNombreCategoria.Location = new Point(530, 48);
        lblNombreCategoria.Name = "lblNombreCategoria";
        lblNombreCategoria.Size = new Size(400, 24);
        lblNombreCategoria.TabIndex = 32;
        lblNombreCategoria.Text = "Nombre";
        //
        // txtCategoria
        //
        txtCategoria.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtCategoria.Location = new Point(530, 74);
        txtCategoria.Name = "txtCategoria";
        txtCategoria.Size = new Size(360, 30);
        txtCategoria.TabIndex = 33;
        txtCategoria.MaxLength = 50;
        //
        // btnGuardarCategoria
        //
        btnGuardarCategoria.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnGuardarCategoria.Location = new Point(530, 120);
        btnGuardarCategoria.Name = "btnGuardarCategoria";
        btnGuardarCategoria.Size = new Size(175, 46);
        btnGuardarCategoria.TabIndex = 34;
        btnGuardarCategoria.Text = "Guardar";
        btnGuardarCategoria.Click += btnGuardarCategoria_Click;
        //
        // btnNuevaCategoria
        //
        btnNuevaCategoria.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnNuevaCategoria.Location = new Point(715, 120);
        btnNuevaCategoria.Name = "btnNuevaCategoria";
        btnNuevaCategoria.Size = new Size(175, 46);
        btnNuevaCategoria.TabIndex = 35;
        btnNuevaCategoria.Text = "Categoría nueva";
        btnNuevaCategoria.Click += btnNuevaCategoria_Click;
        //
        // btnDesactivarCategoria
        //
        btnDesactivarCategoria.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnDesactivarCategoria.Location = new Point(530, 174);
        btnDesactivarCategoria.Name = "btnDesactivarCategoria";
        btnDesactivarCategoria.Size = new Size(360, 42);
        btnDesactivarCategoria.TabIndex = 36;
        btnDesactivarCategoria.Text = "Desactivar";
        btnDesactivarCategoria.Click += btnDesactivarCategoria_Click;
        //
        // FrmProductos
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1000, 680);
        Controls.Add(tabContenido);
        tabContenido.Controls.Add(tabProductos);
        tabContenido.Controls.Add(tabCategorias);
        tabProductos.Controls.Add(lblBuscar);
        tabProductos.Controls.Add(txtBuscar);
        tabProductos.Controls.Add(dgvProductos);
        tabProductos.Controls.Add(pnlEdicion);
        pnlEdicion.Controls.Add(lblEdicion);
        pnlEdicion.Controls.Add(lblCodigo);
        pnlEdicion.Controls.Add(txtCodigo);
        pnlEdicion.Controls.Add(lblNombre);
        pnlEdicion.Controls.Add(txtNombre);
        pnlEdicion.Controls.Add(lblCategoria);
        pnlEdicion.Controls.Add(cboCategoria);
        pnlEdicion.Controls.Add(lblCosto);
        pnlEdicion.Controls.Add(nudCosto);
        pnlEdicion.Controls.Add(lblPrecio);
        pnlEdicion.Controls.Add(nudPrecio);
        pnlEdicion.Controls.Add(lblStockMinimo);
        pnlEdicion.Controls.Add(nudStockMinimo);
        pnlEdicion.Controls.Add(lblStock);
        pnlEdicion.Controls.Add(chkSuelto);
        pnlEdicion.Controls.Add(lblPaquete);
        pnlEdicion.Controls.Add(cboPaquete);
        pnlEdicion.Controls.Add(lblUnidades);
        pnlEdicion.Controls.Add(nudUnidades);
        pnlEdicion.Controls.Add(btnGuardar);
        pnlEdicion.Controls.Add(btnNuevo);
        pnlEdicion.Controls.Add(btnPrecio);
        pnlEdicion.Controls.Add(btnDesactivar);
        tabCategorias.Controls.Add(dgvCategorias);
        tabCategorias.Controls.Add(lblCategoriaEdicion);
        tabCategorias.Controls.Add(lblNombreCategoria);
        tabCategorias.Controls.Add(txtCategoria);
        tabCategorias.Controls.Add(btnGuardarCategoria);
        tabCategorias.Controls.Add(btnNuevaCategoria);
        tabCategorias.Controls.Add(btnDesactivarCategoria);
        Font = new Font("Segoe UI", 10.5F);
        Name = "FrmProductos";
        Text = "Productos";
        ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudCosto).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudStockMinimo).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudUnidades).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvCategorias).EndInit();
        pnlEdicion.ResumeLayout(false);
        tabCategorias.ResumeLayout(false);
        tabProductos.ResumeLayout(false);
        tabContenido.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private TabControl tabContenido;
    private TabPage tabProductos;
    private TabPage tabCategorias;
    private Label lblBuscar;
    private TextBox txtBuscar;
    private DataGridView dgvProductos;
    private Panel pnlEdicion;
    private Label lblEdicion;
    private Label lblCodigo;
    private TextBox txtCodigo;
    private Label lblNombre;
    private TextBox txtNombre;
    private Label lblCategoria;
    private ComboBox cboCategoria;
    private Label lblCosto;
    private NumericUpDown nudCosto;
    private Label lblPrecio;
    private NumericUpDown nudPrecio;
    private Label lblStockMinimo;
    private NumericUpDown nudStockMinimo;
    private Label lblStock;
    private CheckBox chkSuelto;
    private Label lblPaquete;
    private ComboBox cboPaquete;
    private Label lblUnidades;
    private NumericUpDown nudUnidades;
    private Button btnGuardar;
    private Button btnNuevo;
    private Button btnPrecio;
    private Button btnDesactivar;
    private DataGridView dgvCategorias;
    private Label lblCategoriaEdicion;
    private Label lblNombreCategoria;
    private TextBox txtCategoria;
    private Button btnGuardarCategoria;
    private Button btnNuevaCategoria;
    private Button btnDesactivarCategoria;
}
