namespace SIGEMI;

partial class FrmCaja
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
        components = new System.ComponentModel.Container();
        tabContenido = new TabControl();
        tabVender = new TabPage();
        tabVentas = new TabPage();
        pnlSinCaja = new Panel();
        lblSinCaja = new Label();
        btnAbrirCaja = new Button();
        pnlVenta = new Panel();
        lblBuscar = new Label();
        txtBuscar = new TextBox();
        dgvResultados = new DataGridView();
        lblAviso = new Label();
        dgvLineas = new DataGridView();
        btnAbrirPaquete = new Button();
        btnAnotar = new Button();
        lblAtajos = new Label();
        lblTituloTotal = new Label();
        lblTotal = new Label();
        lblFormaPago = new Label();
        rdoEfectivo = new RadioButton();
        rdoTransferencia = new RadioButton();
        pnlEfectivo = new Panel();
        lblRecibido = new Label();
        nudRecibido = new NumericUpDown();
        lblCambio = new Label();
        pnlTransferencia = new Panel();
        chkConfirmada = new CheckBox();
        lblReferencia = new Label();
        txtReferencia = new TextBox();
        btnConfirmar = new Button();
        lblCaja = new Label();
        tmrBusqueda = new System.Windows.Forms.Timer(components);
        dgvVentas = new DataGridView();
        btnVerTicket = new Button();
        btnAnular = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvLineas).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudRecibido).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
        tabContenido.SuspendLayout();
        tabVender.SuspendLayout();
        tabVentas.SuspendLayout();
        pnlSinCaja.SuspendLayout();
        pnlVenta.SuspendLayout();
        pnlEfectivo.SuspendLayout();
        pnlTransferencia.SuspendLayout();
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
        // tabVender
        //
        tabVender.Padding = new Padding(3);
        tabVender.Name = "tabVender";
        tabVender.Size = new Size(972, 622);
        tabVender.TabIndex = 1;
        tabVender.Text = "Vender";
        //
        // tabVentas
        //
        tabVentas.Padding = new Padding(3);
        tabVentas.Name = "tabVentas";
        tabVentas.Size = new Size(972, 622);
        tabVentas.TabIndex = 2;
        tabVentas.Text = "Ventas de la caja";
        //
        // pnlSinCaja
        //
        pnlSinCaja.Name = "pnlSinCaja";
        pnlSinCaja.Size = new Size(972, 622);
        pnlSinCaja.TabIndex = 3;
        pnlSinCaja.Dock = DockStyle.Fill;
        //
        // lblSinCaja
        //
        lblSinCaja.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSinCaja.Location = new Point(40, 60);
        lblSinCaja.Name = "lblSinCaja";
        lblSinCaja.Size = new Size(860, 120);
        lblSinCaja.TabIndex = 4;
        lblSinCaja.Text = "Abra la caja para vender";
        //
        // btnAbrirCaja
        //
        btnAbrirCaja.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnAbrirCaja.Location = new Point(40, 190);
        btnAbrirCaja.Name = "btnAbrirCaja";
        btnAbrirCaja.Size = new Size(260, 56);
        btnAbrirCaja.TabIndex = 5;
        btnAbrirCaja.Text = "Abrir la caja";
        btnAbrirCaja.Click += btnAbrirCaja_Click;
        //
        // pnlVenta
        //
        pnlVenta.Name = "pnlVenta";
        pnlVenta.Size = new Size(972, 622);
        pnlVenta.TabIndex = 6;
        pnlVenta.Dock = DockStyle.Fill;
        //
        // lblBuscar
        //
        lblBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblBuscar.Location = new Point(12, 8);
        lblBuscar.Name = "lblBuscar";
        lblBuscar.Size = new Size(500, 24);
        lblBuscar.TabIndex = 7;
        lblBuscar.Text = "Buscar por código o nombre (F2)";
        //
        // txtBuscar
        //
        txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtBuscar.Location = new Point(12, 34);
        txtBuscar.Name = "txtBuscar";
        txtBuscar.Size = new Size(610, 34);
        txtBuscar.TabIndex = 8;
        txtBuscar.MaxLength = 100;
        txtBuscar.TextChanged += txtBuscar_TextChanged;
        //
        // dgvResultados
        //
        dgvResultados.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvResultados.Location = new Point(12, 74);
        dgvResultados.Name = "dgvResultados";
        dgvResultados.Size = new Size(610, 150);
        dgvResultados.TabIndex = 9;
        dgvResultados.CellDoubleClick += dgvResultados_CellDoubleClick;
        dgvResultados.TabStop = false;
        //
        // lblAviso
        //
        lblAviso.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblAviso.Location = new Point(12, 226);
        lblAviso.Name = "lblAviso";
        lblAviso.Size = new Size(610, 28);
        lblAviso.TabIndex = 10;
        lblAviso.Text = "";
        //
        // dgvLineas
        //
        dgvLineas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvLineas.Location = new Point(12, 256);
        dgvLineas.Name = "dgvLineas";
        dgvLineas.Size = new Size(610, 290);
        dgvLineas.TabIndex = 11;
        dgvLineas.TabStop = false;
        //
        // btnAbrirPaquete
        //
        btnAbrirPaquete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAbrirPaquete.Location = new Point(12, 556);
        btnAbrirPaquete.Name = "btnAbrirPaquete";
        btnAbrirPaquete.Size = new Size(160, 44);
        btnAbrirPaquete.TabIndex = 12;
        btnAbrirPaquete.Text = "Abrir un paquete";
        btnAbrirPaquete.Click += btnAbrirPaquete_Click;
        btnAbrirPaquete.TabStop = false;
        //
        // btnAnotar
        //
        btnAnotar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAnotar.Location = new Point(180, 556);
        btnAnotar.Name = "btnAnotar";
        btnAnotar.Size = new Size(170, 44);
        btnAnotar.TabIndex = 13;
        btnAnotar.Text = "Anotar solicitado";
        btnAnotar.Click += btnAnotar_Click;
        btnAnotar.TabStop = false;
        //
        // lblAtajos
        //
        lblAtajos.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblAtajos.Location = new Point(358, 552);
        lblAtajos.Name = "lblAtajos";
        lblAtajos.Size = new Size(266, 52);
        lblAtajos.TabIndex = 14;
        lblAtajos.Text = "+ y − cantidad · Supr quita\r\nEsc limpia la búsqueda";
        //
        // lblTituloTotal
        //
        lblTituloTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTituloTotal.Location = new Point(640, 8);
        lblTituloTotal.Name = "lblTituloTotal";
        lblTituloTotal.Size = new Size(320, 24);
        lblTituloTotal.TabIndex = 15;
        lblTituloTotal.Text = "Total de la venta";
        //
        // lblTotal
        //
        lblTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTotal.Location = new Point(640, 34);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(320, 92);
        lblTotal.TabIndex = 16;
        lblTotal.Text = "$0,00";
        lblTotal.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblFormaPago
        //
        lblFormaPago.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblFormaPago.Location = new Point(640, 136);
        lblFormaPago.Name = "lblFormaPago";
        lblFormaPago.Size = new Size(320, 24);
        lblFormaPago.TabIndex = 17;
        lblFormaPago.Text = "Forma de pago (F8)";
        //
        // rdoEfectivo
        //
        rdoEfectivo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        rdoEfectivo.Location = new Point(640, 162);
        rdoEfectivo.Name = "rdoEfectivo";
        rdoEfectivo.Size = new Size(150, 30);
        rdoEfectivo.TabIndex = 18;
        rdoEfectivo.Text = "Efectivo";
        rdoEfectivo.Checked = true;
        rdoEfectivo.CheckedChanged += rdoEfectivo_CheckedChanged;
        //
        // rdoTransferencia
        //
        rdoTransferencia.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        rdoTransferencia.Location = new Point(800, 162);
        rdoTransferencia.Name = "rdoTransferencia";
        rdoTransferencia.Size = new Size(160, 30);
        rdoTransferencia.TabIndex = 19;
        rdoTransferencia.Text = "Transferencia";
        //
        // pnlEfectivo
        //
        pnlEfectivo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        pnlEfectivo.Location = new Point(640, 200);
        pnlEfectivo.Name = "pnlEfectivo";
        pnlEfectivo.Size = new Size(320, 170);
        pnlEfectivo.TabIndex = 20;
        //
        // lblRecibido
        //
        lblRecibido.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblRecibido.Location = new Point(0, 0);
        lblRecibido.Name = "lblRecibido";
        lblRecibido.Size = new Size(320, 24);
        lblRecibido.TabIndex = 21;
        lblRecibido.Text = "Recibido (F4)";
        //
        // nudRecibido
        //
        nudRecibido.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        nudRecibido.Location = new Point(0, 28);
        nudRecibido.Name = "nudRecibido";
        nudRecibido.Size = new Size(320, 46);
        nudRecibido.TabIndex = 22;
        nudRecibido.DecimalPlaces = 2;
        nudRecibido.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
        nudRecibido.TextAlign = HorizontalAlignment.Right;
        nudRecibido.ThousandsSeparator = true;
        nudRecibido.ValueChanged += nudRecibido_ValueChanged;
        //
        // lblCambio
        //
        lblCambio.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblCambio.Location = new Point(0, 92);
        lblCambio.Name = "lblCambio";
        lblCambio.Size = new Size(320, 64);
        lblCambio.TabIndex = 23;
        lblCambio.Text = "";
        lblCambio.TextAlign = ContentAlignment.MiddleRight;
        //
        // pnlTransferencia
        //
        pnlTransferencia.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        pnlTransferencia.Location = new Point(640, 200);
        pnlTransferencia.Name = "pnlTransferencia";
        pnlTransferencia.Size = new Size(320, 170);
        pnlTransferencia.TabIndex = 24;
        //
        // chkConfirmada
        //
        chkConfirmada.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        chkConfirmada.Location = new Point(0, 0);
        chkConfirmada.Name = "chkConfirmada";
        chkConfirmada.Size = new Size(320, 54);
        chkConfirmada.TabIndex = 25;
        chkConfirmada.Text = "Vi el aviso del banco con el dinero (F4)";
        //
        // lblReferencia
        //
        lblReferencia.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblReferencia.Location = new Point(0, 62);
        lblReferencia.Name = "lblReferencia";
        lblReferencia.Size = new Size(320, 24);
        lblReferencia.TabIndex = 26;
        lblReferencia.Text = "Número de comprobante (opcional)";
        //
        // txtReferencia
        //
        txtReferencia.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtReferencia.Location = new Point(0, 90);
        txtReferencia.Name = "txtReferencia";
        txtReferencia.Size = new Size(320, 30);
        txtReferencia.TabIndex = 27;
        txtReferencia.MaxLength = 30;
        //
        // btnConfirmar
        //
        btnConfirmar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnConfirmar.Location = new Point(640, 384);
        btnConfirmar.Name = "btnConfirmar";
        btnConfirmar.Size = new Size(320, 62);
        btnConfirmar.TabIndex = 28;
        btnConfirmar.Text = "Confirmar venta (F9)";
        btnConfirmar.Click += btnConfirmar_Click;
        //
        // lblCaja
        //
        lblCaja.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblCaja.Location = new Point(640, 460);
        lblCaja.Name = "lblCaja";
        lblCaja.Size = new Size(320, 90);
        lblCaja.TabIndex = 29;
        lblCaja.Text = "";
        //
        // tmrBusqueda
        //
        tmrBusqueda.Interval = 250;
        tmrBusqueda.Tick += tmrBusqueda_Tick;
        //
        // dgvVentas
        //
        dgvVentas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvVentas.Location = new Point(12, 14);
        dgvVentas.Name = "dgvVentas";
        dgvVentas.Size = new Size(940, 524);
        dgvVentas.TabIndex = 31;
        //
        // btnVerTicket
        //
        btnVerTicket.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnVerTicket.Location = new Point(12, 552);
        btnVerTicket.Name = "btnVerTicket";
        btnVerTicket.Size = new Size(200, 46);
        btnVerTicket.TabIndex = 32;
        btnVerTicket.Text = "Ver ticket";
        btnVerTicket.Click += btnVerTicket_Click;
        //
        // btnAnular
        //
        btnAnular.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAnular.Location = new Point(222, 552);
        btnAnular.Name = "btnAnular";
        btnAnular.Size = new Size(200, 46);
        btnAnular.TabIndex = 33;
        btnAnular.Text = "Anular venta";
        btnAnular.Click += btnAnular_Click;
        //
        // FrmCaja
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1000, 680);
        Controls.Add(tabContenido);
        tabContenido.Controls.Add(tabVender);
        tabContenido.Controls.Add(tabVentas);
        tabVender.Controls.Add(pnlSinCaja);
        tabVender.Controls.Add(pnlVenta);
        pnlSinCaja.Controls.Add(lblSinCaja);
        pnlSinCaja.Controls.Add(btnAbrirCaja);
        pnlVenta.Controls.Add(lblBuscar);
        pnlVenta.Controls.Add(txtBuscar);
        pnlVenta.Controls.Add(dgvResultados);
        pnlVenta.Controls.Add(lblAviso);
        pnlVenta.Controls.Add(dgvLineas);
        pnlVenta.Controls.Add(btnAbrirPaquete);
        pnlVenta.Controls.Add(btnAnotar);
        pnlVenta.Controls.Add(lblAtajos);
        pnlVenta.Controls.Add(lblTituloTotal);
        pnlVenta.Controls.Add(lblTotal);
        pnlVenta.Controls.Add(lblFormaPago);
        pnlVenta.Controls.Add(rdoEfectivo);
        pnlVenta.Controls.Add(rdoTransferencia);
        pnlVenta.Controls.Add(pnlEfectivo);
        pnlVenta.Controls.Add(pnlTransferencia);
        pnlVenta.Controls.Add(btnConfirmar);
        pnlVenta.Controls.Add(lblCaja);
        pnlEfectivo.Controls.Add(lblRecibido);
        pnlEfectivo.Controls.Add(nudRecibido);
        pnlEfectivo.Controls.Add(lblCambio);
        pnlTransferencia.Controls.Add(chkConfirmada);
        pnlTransferencia.Controls.Add(lblReferencia);
        pnlTransferencia.Controls.Add(txtReferencia);
        tabVentas.Controls.Add(dgvVentas);
        tabVentas.Controls.Add(btnVerTicket);
        tabVentas.Controls.Add(btnAnular);
        Font = new Font("Segoe UI", 10.5F);
        Name = "FrmCaja";
        Text = "Vender";
        Load += FrmCaja_Load;
        ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvLineas).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudRecibido).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
        pnlTransferencia.ResumeLayout(false);
        pnlEfectivo.ResumeLayout(false);
        pnlVenta.ResumeLayout(false);
        pnlSinCaja.ResumeLayout(false);
        tabVentas.ResumeLayout(false);
        tabVender.ResumeLayout(false);
        tabContenido.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private TabControl tabContenido;
    private TabPage tabVender;
    private TabPage tabVentas;
    private Panel pnlSinCaja;
    private Label lblSinCaja;
    private Button btnAbrirCaja;
    private Panel pnlVenta;
    private Label lblBuscar;
    private TextBox txtBuscar;
    private DataGridView dgvResultados;
    private Label lblAviso;
    private DataGridView dgvLineas;
    private Button btnAbrirPaquete;
    private Button btnAnotar;
    private Label lblAtajos;
    private Label lblTituloTotal;
    private Label lblTotal;
    private Label lblFormaPago;
    private RadioButton rdoEfectivo;
    private RadioButton rdoTransferencia;
    private Panel pnlEfectivo;
    private Label lblRecibido;
    private NumericUpDown nudRecibido;
    private Label lblCambio;
    private Panel pnlTransferencia;
    private CheckBox chkConfirmada;
    private Label lblReferencia;
    private TextBox txtReferencia;
    private Button btnConfirmar;
    private Label lblCaja;
    private System.Windows.Forms.Timer tmrBusqueda;
    private DataGridView dgvVentas;
    private Button btnVerTicket;
    private Button btnAnular;
}
