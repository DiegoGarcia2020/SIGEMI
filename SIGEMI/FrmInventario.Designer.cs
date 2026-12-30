namespace SIGEMI;

partial class FrmInventario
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
        tabIngreso = new TabPage();
        tabFacturas = new TabPage();
        tabMovimientos = new TabPage();
        tabSolicitados = new TabPage();
        tabProveedores = new TabPage();
        tabStockBajo = new TabPage();
        lblProveedor = new Label();
        cboProveedor = new ComboBox();
        lblFactura = new Label();
        txtFactura = new TextBox();
        lblFecha = new Label();
        dtpFecha = new DateTimePicker();
        lblTotalFactura = new Label();
        nudTotal = new NumericUpDown();
        btnElegirProducto = new Button();
        lblProducto = new Label();
        lblCantidad = new Label();
        nudCantidad = new NumericUpDown();
        lblCosto = new Label();
        nudCosto = new NumericUpDown();
        btnAgregar = new Button();
        dgvLineas = new DataGridView();
        btnQuitar = new Button();
        lblSuma = new Label();
        btnRegistrar = new Button();
        lblDesde = new Label();
        dtpDesde = new DateTimePicker();
        lblHasta = new Label();
        dtpHasta = new DateTimePicker();
        btnConsultar = new Button();
        dgvIngresos = new DataGridView();
        btnAnular = new Button();
        lblTituloBaja = new Label();
        btnProductoBaja = new Button();
        lblProductoBaja = new Label();
        lblCantidadBaja = new Label();
        nudCantidadBaja = new NumericUpDown();
        lblMotivoBaja = new Label();
        txtMotivoBaja = new TextBox();
        btnBaja = new Button();
        lblTituloPaquete = new Label();
        btnProductoSuelto = new Button();
        lblProductoSuelto = new Label();
        lblPaquetes = new Label();
        nudPaquetes = new NumericUpDown();
        btnAbrirPaquete = new Button();
        lblSolicitud = new Label();
        txtSolicitud = new TextBox();
        btnAnotar = new Button();
        dgvSolicitudes = new DataGridView();
        btnAtender = new Button();
        dgvProveedores = new DataGridView();
        lblProveedorEdicion = new Label();
        lblNombreProveedor = new Label();
        txtNombreProveedor = new TextBox();
        lblTelefono = new Label();
        txtTelefono = new TextBox();
        lblRuc = new Label();
        txtRuc = new TextBox();
        btnGuardarProveedor = new Button();
        btnNuevoProveedor = new Button();
        btnDesactivarProveedor = new Button();
        dgvStockBajo = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)nudTotal).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudCosto).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvLineas).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvIngresos).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudCantidadBaja).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudPaquetes).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvSolicitudes).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvProveedores).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvStockBajo).BeginInit();
        tabContenido.SuspendLayout();
        tabIngreso.SuspendLayout();
        tabFacturas.SuspendLayout();
        tabMovimientos.SuspendLayout();
        tabSolicitados.SuspendLayout();
        tabProveedores.SuspendLayout();
        tabStockBajo.SuspendLayout();
        SuspendLayout();
        //
        // tabContenido
        //
        tabContenido.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabContenido.Location = new Point(10, 10);
        tabContenido.Name = "tabContenido";
        tabContenido.Size = new Size(980, 660);
        tabContenido.TabIndex = 0;
        tabContenido.SelectedIndexChanged += tabContenido_SelectedIndexChanged;
        //
        // tabIngreso
        //
        tabIngreso.Padding = new Padding(3);
        tabIngreso.Name = "tabIngreso";
        tabIngreso.Size = new Size(972, 622);
        tabIngreso.TabIndex = 1;
        tabIngreso.Text = "Registrar factura";
        //
        // tabFacturas
        //
        tabFacturas.Padding = new Padding(3);
        tabFacturas.Name = "tabFacturas";
        tabFacturas.Size = new Size(972, 622);
        tabFacturas.TabIndex = 2;
        tabFacturas.Text = "Facturas registradas";
        //
        // tabMovimientos
        //
        tabMovimientos.Padding = new Padding(3);
        tabMovimientos.Name = "tabMovimientos";
        tabMovimientos.Size = new Size(972, 622);
        tabMovimientos.TabIndex = 3;
        tabMovimientos.Text = "Bajas y paquetes";
        //
        // tabSolicitados
        //
        tabSolicitados.Padding = new Padding(3);
        tabSolicitados.Name = "tabSolicitados";
        tabSolicitados.Size = new Size(972, 622);
        tabSolicitados.TabIndex = 4;
        tabSolicitados.Text = "Solicitados";
        //
        // tabProveedores
        //
        tabProveedores.Padding = new Padding(3);
        tabProveedores.Name = "tabProveedores";
        tabProveedores.Size = new Size(972, 622);
        tabProveedores.TabIndex = 5;
        tabProveedores.Text = "Proveedores";
        //
        // tabStockBajo
        //
        tabStockBajo.Padding = new Padding(3);
        tabStockBajo.Name = "tabStockBajo";
        tabStockBajo.Size = new Size(972, 622);
        tabStockBajo.TabIndex = 6;
        tabStockBajo.Text = "Stock bajo";
        //
        // lblProveedor
        //
        lblProveedor.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblProveedor.Location = new Point(12, 12);
        lblProveedor.Name = "lblProveedor";
        lblProveedor.Size = new Size(280, 24);
        lblProveedor.TabIndex = 7;
        lblProveedor.Text = "&Proveedor";
        //
        // cboProveedor
        //
        cboProveedor.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        cboProveedor.Location = new Point(12, 38);
        cboProveedor.Name = "cboProveedor";
        cboProveedor.Size = new Size(280, 30);
        cboProveedor.TabIndex = 8;
        cboProveedor.DropDownStyle = ComboBoxStyle.DropDownList;
        //
        // lblFactura
        //
        lblFactura.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblFactura.Location = new Point(304, 12);
        lblFactura.Name = "lblFactura";
        lblFactura.Size = new Size(160, 24);
        lblFactura.TabIndex = 9;
        lblFactura.Text = "&Número de factura";
        //
        // txtFactura
        //
        txtFactura.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtFactura.Location = new Point(304, 38);
        txtFactura.Name = "txtFactura";
        txtFactura.Size = new Size(160, 30);
        txtFactura.TabIndex = 10;
        txtFactura.MaxLength = 20;
        //
        // lblFecha
        //
        lblFecha.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblFecha.Location = new Point(476, 12);
        lblFecha.Name = "lblFecha";
        lblFecha.Size = new Size(150, 24);
        lblFecha.TabIndex = 11;
        lblFecha.Text = "&Fecha de la factura";
        //
        // dtpFecha
        //
        dtpFecha.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        dtpFecha.Location = new Point(476, 38);
        dtpFecha.Name = "dtpFecha";
        dtpFecha.Size = new Size(130, 30);
        dtpFecha.TabIndex = 12;
        dtpFecha.Format = DateTimePickerFormat.Short;
        //
        // lblTotalFactura
        //
        lblTotalFactura.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTotalFactura.Location = new Point(628, 12);
        lblTotalFactura.Name = "lblTotalFactura";
        lblTotalFactura.Size = new Size(150, 24);
        lblTotalFactura.TabIndex = 13;
        lblTotalFactura.Text = "&Total de la factura";
        //
        // nudTotal
        //
        nudTotal.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        nudTotal.Location = new Point(628, 38);
        nudTotal.Name = "nudTotal";
        nudTotal.Size = new Size(130, 30);
        nudTotal.TabIndex = 14;
        nudTotal.DecimalPlaces = 2;
        nudTotal.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
        nudTotal.TextAlign = HorizontalAlignment.Right;
        nudTotal.ThousandsSeparator = true;
        //
        // btnElegirProducto
        //
        btnElegirProducto.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnElegirProducto.Location = new Point(12, 88);
        btnElegirProducto.Name = "btnElegirProducto";
        btnElegirProducto.Size = new Size(150, 42);
        btnElegirProducto.TabIndex = 15;
        btnElegirProducto.Text = "&Elegir producto";
        btnElegirProducto.Click += btnElegirProducto_Click;
        //
        // lblProducto
        //
        lblProducto.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblProducto.Location = new Point(172, 82);
        lblProducto.Name = "lblProducto";
        lblProducto.Size = new Size(260, 52);
        lblProducto.TabIndex = 16;
        lblProducto.Text = "Ningún producto elegido";
        lblProducto.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblCantidad
        //
        lblCantidad.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblCantidad.Location = new Point(440, 76);
        lblCantidad.Name = "lblCantidad";
        lblCantidad.Size = new Size(90, 24);
        lblCantidad.TabIndex = 17;
        lblCantidad.Text = "&Cantidad";
        //
        // nudCantidad
        //
        nudCantidad.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        nudCantidad.Location = new Point(440, 100);
        nudCantidad.Name = "nudCantidad";
        nudCantidad.Size = new Size(90, 30);
        nudCantidad.TabIndex = 18;
        nudCantidad.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
        nudCantidad.TextAlign = HorizontalAlignment.Right;
        nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // lblCosto
        //
        lblCosto.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblCosto.Location = new Point(540, 76);
        lblCosto.Name = "lblCosto";
        lblCosto.Size = new Size(120, 24);
        lblCosto.TabIndex = 19;
        lblCosto.Text = "C&osto unitario";
        //
        // nudCosto
        //
        nudCosto.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        nudCosto.Location = new Point(540, 100);
        nudCosto.Name = "nudCosto";
        nudCosto.Size = new Size(120, 30);
        nudCosto.TabIndex = 20;
        nudCosto.DecimalPlaces = 2;
        nudCosto.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
        nudCosto.TextAlign = HorizontalAlignment.Right;
        nudCosto.ThousandsSeparator = true;
        //
        // btnAgregar
        //
        btnAgregar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnAgregar.Location = new Point(670, 92);
        btnAgregar.Name = "btnAgregar";
        btnAgregar.Size = new Size(120, 42);
        btnAgregar.TabIndex = 21;
        btnAgregar.Text = "&Agregar";
        btnAgregar.Click += btnAgregar_Click;
        //
        // dgvLineas
        //
        dgvLineas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvLineas.Location = new Point(12, 148);
        dgvLineas.Name = "dgvLineas";
        dgvLineas.Size = new Size(940, 390);
        dgvLineas.TabIndex = 22;
        //
        // btnQuitar
        //
        btnQuitar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnQuitar.Location = new Point(12, 552);
        btnQuitar.Name = "btnQuitar";
        btnQuitar.Size = new Size(150, 46);
        btnQuitar.TabIndex = 23;
        btnQuitar.Text = "&Quitar línea";
        btnQuitar.Click += btnQuitar_Click;
        //
        // lblSuma
        //
        lblSuma.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblSuma.Location = new Point(180, 552);
        lblSuma.Name = "lblSuma";
        lblSuma.Size = new Size(500, 46);
        lblSuma.TabIndex = 24;
        lblSuma.Text = "";
        lblSuma.TextAlign = ContentAlignment.MiddleRight;
        //
        // btnRegistrar
        //
        btnRegistrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnRegistrar.Location = new Point(702, 552);
        btnRegistrar.Name = "btnRegistrar";
        btnRegistrar.Size = new Size(250, 46);
        btnRegistrar.TabIndex = 25;
        btnRegistrar.Text = "&Registrar factura";
        btnRegistrar.Click += btnRegistrar_Click;
        //
        // lblDesde
        //
        lblDesde.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblDesde.Location = new Point(12, 12);
        lblDesde.Name = "lblDesde";
        lblDesde.Size = new Size(140, 24);
        lblDesde.TabIndex = 26;
        lblDesde.Text = "Desde";
        //
        // dtpDesde
        //
        dtpDesde.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        dtpDesde.Location = new Point(12, 38);
        dtpDesde.Name = "dtpDesde";
        dtpDesde.Size = new Size(140, 30);
        dtpDesde.TabIndex = 27;
        dtpDesde.Format = DateTimePickerFormat.Short;
        //
        // lblHasta
        //
        lblHasta.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblHasta.Location = new Point(164, 12);
        lblHasta.Name = "lblHasta";
        lblHasta.Size = new Size(140, 24);
        lblHasta.TabIndex = 28;
        lblHasta.Text = "Hasta";
        //
        // dtpHasta
        //
        dtpHasta.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        dtpHasta.Location = new Point(164, 38);
        dtpHasta.Name = "dtpHasta";
        dtpHasta.Size = new Size(140, 30);
        dtpHasta.TabIndex = 29;
        dtpHasta.Format = DateTimePickerFormat.Short;
        //
        // btnConsultar
        //
        btnConsultar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnConsultar.Location = new Point(316, 30);
        btnConsultar.Name = "btnConsultar";
        btnConsultar.Size = new Size(140, 42);
        btnConsultar.TabIndex = 30;
        btnConsultar.Text = "Consultar";
        btnConsultar.Click += btnConsultar_Click;
        //
        // dgvIngresos
        //
        dgvIngresos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvIngresos.Location = new Point(12, 86);
        dgvIngresos.Name = "dgvIngresos";
        dgvIngresos.Size = new Size(940, 452);
        dgvIngresos.TabIndex = 31;
        //
        // btnAnular
        //
        btnAnular.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAnular.Location = new Point(12, 552);
        btnAnular.Name = "btnAnular";
        btnAnular.Size = new Size(220, 46);
        btnAnular.TabIndex = 32;
        btnAnular.Text = "Anular factura";
        btnAnular.Click += btnAnular_Click;
        //
        // lblTituloBaja
        //
        lblTituloBaja.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTituloBaja.Location = new Point(12, 14);
        lblTituloBaja.Name = "lblTituloBaja";
        lblTituloBaja.Size = new Size(440, 30);
        lblTituloBaja.TabIndex = 33;
        lblTituloBaja.Text = "Dar de baja productos dañados o vencidos";
        //
        // btnProductoBaja
        //
        btnProductoBaja.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnProductoBaja.Location = new Point(12, 54);
        btnProductoBaja.Name = "btnProductoBaja";
        btnProductoBaja.Size = new Size(180, 42);
        btnProductoBaja.TabIndex = 34;
        btnProductoBaja.Text = "Elegir producto";
        btnProductoBaja.Click += btnProductoBaja_Click;
        //
        // lblProductoBaja
        //
        lblProductoBaja.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblProductoBaja.Location = new Point(12, 104);
        lblProductoBaja.Name = "lblProductoBaja";
        lblProductoBaja.Size = new Size(440, 50);
        lblProductoBaja.TabIndex = 35;
        lblProductoBaja.Text = "Ningún producto elegido";
        //
        // lblCantidadBaja
        //
        lblCantidadBaja.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblCantidadBaja.Location = new Point(12, 160);
        lblCantidadBaja.Name = "lblCantidadBaja";
        lblCantidadBaja.Size = new Size(200, 24);
        lblCantidadBaja.TabIndex = 36;
        lblCantidadBaja.Text = "Cantidad";
        //
        // nudCantidadBaja
        //
        nudCantidadBaja.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        nudCantidadBaja.Location = new Point(12, 186);
        nudCantidadBaja.Name = "nudCantidadBaja";
        nudCantidadBaja.Size = new Size(120, 30);
        nudCantidadBaja.TabIndex = 37;
        nudCantidadBaja.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
        nudCantidadBaja.TextAlign = HorizontalAlignment.Right;
        nudCantidadBaja.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudCantidadBaja.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // lblMotivoBaja
        //
        lblMotivoBaja.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblMotivoBaja.Location = new Point(12, 226);
        lblMotivoBaja.Name = "lblMotivoBaja";
        lblMotivoBaja.Size = new Size(440, 24);
        lblMotivoBaja.TabIndex = 38;
        lblMotivoBaja.Text = "Motivo";
        //
        // txtMotivoBaja
        //
        txtMotivoBaja.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtMotivoBaja.Location = new Point(12, 252);
        txtMotivoBaja.Name = "txtMotivoBaja";
        txtMotivoBaja.Size = new Size(440, 30);
        txtMotivoBaja.TabIndex = 39;
        txtMotivoBaja.MaxLength = 200;
        //
        // btnBaja
        //
        btnBaja.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnBaja.Location = new Point(12, 300);
        btnBaja.Name = "btnBaja";
        btnBaja.Size = new Size(220, 46);
        btnBaja.TabIndex = 40;
        btnBaja.Text = "Registrar baja";
        btnBaja.Click += btnBaja_Click;
        //
        // lblTituloPaquete
        //
        lblTituloPaquete.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTituloPaquete.Location = new Point(500, 14);
        lblTituloPaquete.Name = "lblTituloPaquete";
        lblTituloPaquete.Size = new Size(440, 30);
        lblTituloPaquete.TabIndex = 41;
        lblTituloPaquete.Text = "Abrir paquetes para vender suelto";
        //
        // btnProductoSuelto
        //
        btnProductoSuelto.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnProductoSuelto.Location = new Point(500, 54);
        btnProductoSuelto.Name = "btnProductoSuelto";
        btnProductoSuelto.Size = new Size(220, 42);
        btnProductoSuelto.TabIndex = 42;
        btnProductoSuelto.Text = "Elegir producto suelto";
        btnProductoSuelto.Click += btnProductoSuelto_Click;
        //
        // lblProductoSuelto
        //
        lblProductoSuelto.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblProductoSuelto.Location = new Point(500, 104);
        lblProductoSuelto.Name = "lblProductoSuelto";
        lblProductoSuelto.Size = new Size(440, 50);
        lblProductoSuelto.TabIndex = 43;
        lblProductoSuelto.Text = "Ningún producto elegido";
        //
        // lblPaquetes
        //
        lblPaquetes.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblPaquetes.Location = new Point(500, 160);
        lblPaquetes.Name = "lblPaquetes";
        lblPaquetes.Size = new Size(200, 24);
        lblPaquetes.TabIndex = 44;
        lblPaquetes.Text = "Paquetes que se abren";
        //
        // nudPaquetes
        //
        nudPaquetes.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        nudPaquetes.Location = new Point(500, 186);
        nudPaquetes.Name = "nudPaquetes";
        nudPaquetes.Size = new Size(120, 30);
        nudPaquetes.TabIndex = 45;
        nudPaquetes.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
        nudPaquetes.TextAlign = HorizontalAlignment.Right;
        nudPaquetes.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudPaquetes.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // btnAbrirPaquete
        //
        btnAbrirPaquete.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnAbrirPaquete.Location = new Point(500, 300);
        btnAbrirPaquete.Name = "btnAbrirPaquete";
        btnAbrirPaquete.Size = new Size(220, 46);
        btnAbrirPaquete.TabIndex = 46;
        btnAbrirPaquete.Text = "Abrir paquete";
        btnAbrirPaquete.Click += btnAbrirPaquete_Click;
        //
        // lblSolicitud
        //
        lblSolicitud.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSolicitud.Location = new Point(12, 12);
        lblSolicitud.Name = "lblSolicitud";
        lblSolicitud.Size = new Size(500, 24);
        lblSolicitud.TabIndex = 47;
        lblSolicitud.Text = "Producto que pidieron y no había";
        //
        // txtSolicitud
        //
        txtSolicitud.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtSolicitud.Location = new Point(12, 38);
        txtSolicitud.Name = "txtSolicitud";
        txtSolicitud.Size = new Size(500, 30);
        txtSolicitud.TabIndex = 48;
        txtSolicitud.MaxLength = 100;
        //
        // btnAnotar
        //
        btnAnotar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnAnotar.Location = new Point(524, 30);
        btnAnotar.Name = "btnAnotar";
        btnAnotar.Size = new Size(140, 42);
        btnAnotar.TabIndex = 49;
        btnAnotar.Text = "Anotar";
        btnAnotar.Click += btnAnotar_Click;
        //
        // dgvSolicitudes
        //
        dgvSolicitudes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvSolicitudes.Location = new Point(12, 86);
        dgvSolicitudes.Name = "dgvSolicitudes";
        dgvSolicitudes.Size = new Size(940, 452);
        dgvSolicitudes.TabIndex = 50;
        //
        // btnAtender
        //
        btnAtender.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAtender.Location = new Point(12, 552);
        btnAtender.Name = "btnAtender";
        btnAtender.Size = new Size(220, 46);
        btnAtender.TabIndex = 51;
        btnAtender.Text = "Marcar como atendido";
        btnAtender.Click += btnAtender_Click;
        //
        // dgvProveedores
        //
        dgvProveedores.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        dgvProveedores.Location = new Point(12, 14);
        dgvProveedores.Name = "dgvProveedores";
        dgvProveedores.Size = new Size(560, 596);
        dgvProveedores.TabIndex = 52;
        dgvProveedores.SelectionChanged += dgvProveedores_SelectionChanged;
        //
        // lblProveedorEdicion
        //
        lblProveedorEdicion.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblProveedorEdicion.Location = new Point(590, 14);
        lblProveedorEdicion.Name = "lblProveedorEdicion";
        lblProveedorEdicion.Size = new Size(360, 28);
        lblProveedorEdicion.TabIndex = 53;
        lblProveedorEdicion.Text = "Proveedor nuevo";
        //
        // lblNombreProveedor
        //
        lblNombreProveedor.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblNombreProveedor.Location = new Point(590, 48);
        lblNombreProveedor.Name = "lblNombreProveedor";
        lblNombreProveedor.Size = new Size(360, 24);
        lblNombreProveedor.TabIndex = 54;
        lblNombreProveedor.Text = "Nombre";
        //
        // txtNombreProveedor
        //
        txtNombreProveedor.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtNombreProveedor.Location = new Point(590, 74);
        txtNombreProveedor.Name = "txtNombreProveedor";
        txtNombreProveedor.Size = new Size(360, 30);
        txtNombreProveedor.TabIndex = 55;
        txtNombreProveedor.MaxLength = 100;
        //
        // lblTelefono
        //
        lblTelefono.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTelefono.Location = new Point(590, 114);
        lblTelefono.Name = "lblTelefono";
        lblTelefono.Size = new Size(360, 24);
        lblTelefono.TabIndex = 56;
        lblTelefono.Text = "Teléfono (opcional)";
        //
        // txtTelefono
        //
        txtTelefono.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtTelefono.Location = new Point(590, 140);
        txtTelefono.Name = "txtTelefono";
        txtTelefono.Size = new Size(360, 30);
        txtTelefono.TabIndex = 57;
        txtTelefono.MaxLength = 15;
        //
        // lblRuc
        //
        lblRuc.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblRuc.Location = new Point(590, 180);
        lblRuc.Name = "lblRuc";
        lblRuc.Size = new Size(360, 24);
        lblRuc.TabIndex = 58;
        lblRuc.Text = "RUC (opcional)";
        //
        // txtRuc
        //
        txtRuc.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtRuc.Location = new Point(590, 206);
        txtRuc.Name = "txtRuc";
        txtRuc.Size = new Size(360, 30);
        txtRuc.TabIndex = 59;
        txtRuc.MaxLength = 13;
        //
        // btnGuardarProveedor
        //
        btnGuardarProveedor.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnGuardarProveedor.Location = new Point(590, 254);
        btnGuardarProveedor.Name = "btnGuardarProveedor";
        btnGuardarProveedor.Size = new Size(175, 46);
        btnGuardarProveedor.TabIndex = 60;
        btnGuardarProveedor.Text = "Guardar";
        btnGuardarProveedor.Click += btnGuardarProveedor_Click;
        //
        // btnNuevoProveedor
        //
        btnNuevoProveedor.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnNuevoProveedor.Location = new Point(775, 254);
        btnNuevoProveedor.Name = "btnNuevoProveedor";
        btnNuevoProveedor.Size = new Size(175, 46);
        btnNuevoProveedor.TabIndex = 61;
        btnNuevoProveedor.Text = "Proveedor nuevo";
        btnNuevoProveedor.Click += btnNuevoProveedor_Click;
        //
        // btnDesactivarProveedor
        //
        btnDesactivarProveedor.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnDesactivarProveedor.Location = new Point(590, 308);
        btnDesactivarProveedor.Name = "btnDesactivarProveedor";
        btnDesactivarProveedor.Size = new Size(360, 42);
        btnDesactivarProveedor.TabIndex = 62;
        btnDesactivarProveedor.Text = "Desactivar";
        btnDesactivarProveedor.Click += btnDesactivarProveedor_Click;
        //
        // dgvStockBajo
        //
        dgvStockBajo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvStockBajo.Location = new Point(12, 14);
        dgvStockBajo.Name = "dgvStockBajo";
        dgvStockBajo.Size = new Size(940, 596);
        dgvStockBajo.TabIndex = 63;
        //
        // FrmInventario
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1000, 680);
        Controls.Add(tabContenido);
        tabContenido.Controls.Add(tabIngreso);
        tabContenido.Controls.Add(tabFacturas);
        tabContenido.Controls.Add(tabMovimientos);
        tabContenido.Controls.Add(tabSolicitados);
        tabContenido.Controls.Add(tabProveedores);
        tabContenido.Controls.Add(tabStockBajo);
        tabIngreso.Controls.Add(lblProveedor);
        tabIngreso.Controls.Add(cboProveedor);
        tabIngreso.Controls.Add(lblFactura);
        tabIngreso.Controls.Add(txtFactura);
        tabIngreso.Controls.Add(lblFecha);
        tabIngreso.Controls.Add(dtpFecha);
        tabIngreso.Controls.Add(lblTotalFactura);
        tabIngreso.Controls.Add(nudTotal);
        tabIngreso.Controls.Add(btnElegirProducto);
        tabIngreso.Controls.Add(lblProducto);
        tabIngreso.Controls.Add(lblCantidad);
        tabIngreso.Controls.Add(nudCantidad);
        tabIngreso.Controls.Add(lblCosto);
        tabIngreso.Controls.Add(nudCosto);
        tabIngreso.Controls.Add(btnAgregar);
        tabIngreso.Controls.Add(dgvLineas);
        tabIngreso.Controls.Add(btnQuitar);
        tabIngreso.Controls.Add(lblSuma);
        tabIngreso.Controls.Add(btnRegistrar);
        tabFacturas.Controls.Add(lblDesde);
        tabFacturas.Controls.Add(dtpDesde);
        tabFacturas.Controls.Add(lblHasta);
        tabFacturas.Controls.Add(dtpHasta);
        tabFacturas.Controls.Add(btnConsultar);
        tabFacturas.Controls.Add(dgvIngresos);
        tabFacturas.Controls.Add(btnAnular);
        tabMovimientos.Controls.Add(lblTituloBaja);
        tabMovimientos.Controls.Add(btnProductoBaja);
        tabMovimientos.Controls.Add(lblProductoBaja);
        tabMovimientos.Controls.Add(lblCantidadBaja);
        tabMovimientos.Controls.Add(nudCantidadBaja);
        tabMovimientos.Controls.Add(lblMotivoBaja);
        tabMovimientos.Controls.Add(txtMotivoBaja);
        tabMovimientos.Controls.Add(btnBaja);
        tabMovimientos.Controls.Add(lblTituloPaquete);
        tabMovimientos.Controls.Add(btnProductoSuelto);
        tabMovimientos.Controls.Add(lblProductoSuelto);
        tabMovimientos.Controls.Add(lblPaquetes);
        tabMovimientos.Controls.Add(nudPaquetes);
        tabMovimientos.Controls.Add(btnAbrirPaquete);
        tabSolicitados.Controls.Add(lblSolicitud);
        tabSolicitados.Controls.Add(txtSolicitud);
        tabSolicitados.Controls.Add(btnAnotar);
        tabSolicitados.Controls.Add(dgvSolicitudes);
        tabSolicitados.Controls.Add(btnAtender);
        tabProveedores.Controls.Add(dgvProveedores);
        tabProveedores.Controls.Add(lblProveedorEdicion);
        tabProveedores.Controls.Add(lblNombreProveedor);
        tabProveedores.Controls.Add(txtNombreProveedor);
        tabProveedores.Controls.Add(lblTelefono);
        tabProveedores.Controls.Add(txtTelefono);
        tabProveedores.Controls.Add(lblRuc);
        tabProveedores.Controls.Add(txtRuc);
        tabProveedores.Controls.Add(btnGuardarProveedor);
        tabProveedores.Controls.Add(btnNuevoProveedor);
        tabProveedores.Controls.Add(btnDesactivarProveedor);
        tabStockBajo.Controls.Add(dgvStockBajo);
        Font = new Font("Segoe UI", 10.5F);
        Name = "FrmInventario";
        Text = "Inventario";
        ((System.ComponentModel.ISupportInitialize)nudTotal).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudCosto).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvLineas).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvIngresos).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudCantidadBaja).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudPaquetes).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvSolicitudes).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvProveedores).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvStockBajo).EndInit();
        tabStockBajo.ResumeLayout(false);
        tabProveedores.ResumeLayout(false);
        tabSolicitados.ResumeLayout(false);
        tabMovimientos.ResumeLayout(false);
        tabFacturas.ResumeLayout(false);
        tabIngreso.ResumeLayout(false);
        tabContenido.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private TabControl tabContenido;
    private TabPage tabIngreso;
    private TabPage tabFacturas;
    private TabPage tabMovimientos;
    private TabPage tabSolicitados;
    private TabPage tabProveedores;
    private TabPage tabStockBajo;
    private Label lblProveedor;
    private ComboBox cboProveedor;
    private Label lblFactura;
    private TextBox txtFactura;
    private Label lblFecha;
    private DateTimePicker dtpFecha;
    private Label lblTotalFactura;
    private NumericUpDown nudTotal;
    private Button btnElegirProducto;
    private Label lblProducto;
    private Label lblCantidad;
    private NumericUpDown nudCantidad;
    private Label lblCosto;
    private NumericUpDown nudCosto;
    private Button btnAgregar;
    private DataGridView dgvLineas;
    private Button btnQuitar;
    private Label lblSuma;
    private Button btnRegistrar;
    private Label lblDesde;
    private DateTimePicker dtpDesde;
    private Label lblHasta;
    private DateTimePicker dtpHasta;
    private Button btnConsultar;
    private DataGridView dgvIngresos;
    private Button btnAnular;
    private Label lblTituloBaja;
    private Button btnProductoBaja;
    private Label lblProductoBaja;
    private Label lblCantidadBaja;
    private NumericUpDown nudCantidadBaja;
    private Label lblMotivoBaja;
    private TextBox txtMotivoBaja;
    private Button btnBaja;
    private Label lblTituloPaquete;
    private Button btnProductoSuelto;
    private Label lblProductoSuelto;
    private Label lblPaquetes;
    private NumericUpDown nudPaquetes;
    private Button btnAbrirPaquete;
    private Label lblSolicitud;
    private TextBox txtSolicitud;
    private Button btnAnotar;
    private DataGridView dgvSolicitudes;
    private Button btnAtender;
    private DataGridView dgvProveedores;
    private Label lblProveedorEdicion;
    private Label lblNombreProveedor;
    private TextBox txtNombreProveedor;
    private Label lblTelefono;
    private TextBox txtTelefono;
    private Label lblRuc;
    private TextBox txtRuc;
    private Button btnGuardarProveedor;
    private Button btnNuevoProveedor;
    private Button btnDesactivarProveedor;
    private DataGridView dgvStockBajo;
}
