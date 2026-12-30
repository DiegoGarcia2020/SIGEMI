namespace SIGEMI;

partial class FrmPrincipal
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
        pnlMenu = new Panel();
        lblMarca = new Label();
        lblUsuario = new Label();
        btnPanel = new Button();
        btnCaja = new Button();
        btnCierreCaja = new Button();
        btnProductos = new Button();
        btnInventario = new Button();
        btnReportes = new Button();
        btnUsuarios = new Button();
        btnRespaldar = new Button();
        btnRestaurar = new Button();
        btnCerrarSesion = new Button();
        pnlContenido = new Panel();
        pnlPanel = new Panel();
        lblTitulo = new Label();
        lblTituloTotal = new Label();
        lblTotalVendido = new Label();
        lblTituloNumeroVentas = new Label();
        lblNumeroVentas = new Label();
        lblTituloProductosVendidos = new Label();
        lblProductosVendidos = new Label();
        lblTituloGanancia = new Label();
        lblGanancia = new Label();
        lblTituloEfectivo = new Label();
        lblEfectivo = new Label();
        lblTituloTransferencia = new Label();
        lblTransferencia = new Label();
        lblTituloStockBajo = new Label();
        lblStockBajo = new Label();
        lblTituloSolicitudes = new Label();
        lblSolicitudes = new Label();
        btnVerStockBajo = new Button();
        btnVerSolicitudes = new Button();
        lblEstado = new Label();
        tmrInactividad = new System.Windows.Forms.Timer(components);
        pnlMenu.SuspendLayout();
        pnlContenido.SuspendLayout();
        pnlPanel.SuspendLayout();
        SuspendLayout();
        //
        // pnlMenu
        //
        pnlMenu.Name = "pnlMenu";
        pnlMenu.Size = new Size(200, 720);
        pnlMenu.TabIndex = 0;
        pnlMenu.Dock = DockStyle.Left;
        //
        // lblMarca
        //
        lblMarca.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblMarca.Location = new Point(8, 10);
        lblMarca.Name = "lblMarca";
        lblMarca.Size = new Size(184, 40);
        lblMarca.TabIndex = 1;
        lblMarca.Text = "SIGEMI";
        //
        // lblUsuario
        //
        lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblUsuario.Location = new Point(8, 52);
        lblUsuario.Name = "lblUsuario";
        lblUsuario.Size = new Size(184, 46);
        lblUsuario.TabIndex = 2;
        lblUsuario.Text = "";
        //
        // btnPanel
        //
        btnPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnPanel.Location = new Point(8, 108);
        btnPanel.Name = "btnPanel";
        btnPanel.Size = new Size(184, 42);
        btnPanel.TabIndex = 3;
        btnPanel.Text = "Panel del día";
        btnPanel.Click += btnPanel_Click;
        //
        // btnCaja
        //
        btnCaja.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnCaja.Location = new Point(8, 152);
        btnCaja.Name = "btnCaja";
        btnCaja.Size = new Size(184, 42);
        btnCaja.TabIndex = 4;
        btnCaja.Text = "Vender";
        btnCaja.Click += btnCaja_Click;
        //
        // btnCierreCaja
        //
        btnCierreCaja.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnCierreCaja.Location = new Point(8, 196);
        btnCierreCaja.Name = "btnCierreCaja";
        btnCierreCaja.Size = new Size(184, 42);
        btnCierreCaja.TabIndex = 5;
        btnCierreCaja.Text = "Cerrar caja";
        btnCierreCaja.Click += btnCierreCaja_Click;
        //
        // btnProductos
        //
        btnProductos.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnProductos.Location = new Point(8, 240);
        btnProductos.Name = "btnProductos";
        btnProductos.Size = new Size(184, 42);
        btnProductos.TabIndex = 6;
        btnProductos.Text = "Productos";
        btnProductos.Click += btnProductos_Click;
        //
        // btnInventario
        //
        btnInventario.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnInventario.Location = new Point(8, 284);
        btnInventario.Name = "btnInventario";
        btnInventario.Size = new Size(184, 42);
        btnInventario.TabIndex = 7;
        btnInventario.Text = "Inventario";
        btnInventario.Click += btnInventario_Click;
        //
        // btnReportes
        //
        btnReportes.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnReportes.Location = new Point(8, 328);
        btnReportes.Name = "btnReportes";
        btnReportes.Size = new Size(184, 42);
        btnReportes.TabIndex = 8;
        btnReportes.Text = "Reportes";
        btnReportes.Click += btnReportes_Click;
        //
        // btnUsuarios
        //
        btnUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnUsuarios.Location = new Point(8, 372);
        btnUsuarios.Name = "btnUsuarios";
        btnUsuarios.Size = new Size(184, 42);
        btnUsuarios.TabIndex = 9;
        btnUsuarios.Text = "Usuarios";
        btnUsuarios.Click += btnUsuarios_Click;
        //
        // btnRespaldar
        //
        btnRespaldar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnRespaldar.Location = new Point(8, 416);
        btnRespaldar.Name = "btnRespaldar";
        btnRespaldar.Size = new Size(184, 42);
        btnRespaldar.TabIndex = 10;
        btnRespaldar.Text = "Respaldar";
        btnRespaldar.Click += btnRespaldar_Click;
        //
        // btnRestaurar
        //
        btnRestaurar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnRestaurar.Location = new Point(8, 460);
        btnRestaurar.Name = "btnRestaurar";
        btnRestaurar.Size = new Size(184, 42);
        btnRestaurar.TabIndex = 11;
        btnRestaurar.Text = "Restaurar";
        btnRestaurar.Click += btnRestaurar_Click;
        //
        // btnCerrarSesion
        //
        btnCerrarSesion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnCerrarSesion.Location = new Point(8, 668);
        btnCerrarSesion.Name = "btnCerrarSesion";
        btnCerrarSesion.Size = new Size(184, 42);
        btnCerrarSesion.TabIndex = 12;
        btnCerrarSesion.Text = "Cerrar sesión";
        btnCerrarSesion.Click += btnCerrarSesion_Click;
        //
        // pnlContenido
        //
        pnlContenido.Name = "pnlContenido";
        pnlContenido.Size = new Size(1000, 720);
        pnlContenido.TabIndex = 13;
        pnlContenido.Dock = DockStyle.Fill;
        //
        // pnlPanel
        //
        pnlPanel.Name = "pnlPanel";
        pnlPanel.Size = new Size(1000, 720);
        pnlPanel.TabIndex = 14;
        pnlPanel.Dock = DockStyle.Fill;
        //
        // lblTitulo
        //
        lblTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTitulo.Location = new Point(24, 20);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(700, 40);
        lblTitulo.TabIndex = 15;
        lblTitulo.Text = "Panel del día";
        //
        // lblTituloTotal
        //
        lblTituloTotal.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTituloTotal.Location = new Point(24, 74);
        lblTituloTotal.Name = "lblTituloTotal";
        lblTituloTotal.Size = new Size(360, 26);
        lblTituloTotal.TabIndex = 16;
        lblTituloTotal.Text = "Total vendido hoy";
        //
        // lblTotalVendido
        //
        lblTotalVendido.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTotalVendido.Location = new Point(24, 102);
        lblTotalVendido.Name = "lblTotalVendido";
        lblTotalVendido.Size = new Size(360, 84);
        lblTotalVendido.TabIndex = 17;
        lblTotalVendido.Text = "";
        //
        // lblTituloNumeroVentas
        //
        lblTituloNumeroVentas.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTituloNumeroVentas.Location = new Point(24, 216);
        lblTituloNumeroVentas.Name = "lblTituloNumeroVentas";
        lblTituloNumeroVentas.Size = new Size(250, 24);
        lblTituloNumeroVentas.TabIndex = 18;
        lblTituloNumeroVentas.Text = "Ventas";
        //
        // lblNumeroVentas
        //
        lblNumeroVentas.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblNumeroVentas.Location = new Point(24, 240);
        lblNumeroVentas.Name = "lblNumeroVentas";
        lblNumeroVentas.Size = new Size(250, 40);
        lblNumeroVentas.TabIndex = 19;
        lblNumeroVentas.Text = "";
        //
        // lblTituloProductosVendidos
        //
        lblTituloProductosVendidos.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTituloProductosVendidos.Location = new Point(290, 216);
        lblTituloProductosVendidos.Name = "lblTituloProductosVendidos";
        lblTituloProductosVendidos.Size = new Size(250, 24);
        lblTituloProductosVendidos.TabIndex = 20;
        lblTituloProductosVendidos.Text = "Productos vendidos";
        //
        // lblProductosVendidos
        //
        lblProductosVendidos.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblProductosVendidos.Location = new Point(290, 240);
        lblProductosVendidos.Name = "lblProductosVendidos";
        lblProductosVendidos.Size = new Size(250, 40);
        lblProductosVendidos.TabIndex = 21;
        lblProductosVendidos.Text = "";
        //
        // lblTituloGanancia
        //
        lblTituloGanancia.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTituloGanancia.Location = new Point(556, 216);
        lblTituloGanancia.Name = "lblTituloGanancia";
        lblTituloGanancia.Size = new Size(250, 24);
        lblTituloGanancia.TabIndex = 22;
        lblTituloGanancia.Text = "Ganancia";
        //
        // lblGanancia
        //
        lblGanancia.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblGanancia.Location = new Point(556, 240);
        lblGanancia.Name = "lblGanancia";
        lblGanancia.Size = new Size(250, 40);
        lblGanancia.TabIndex = 23;
        lblGanancia.Text = "";
        //
        // lblTituloEfectivo
        //
        lblTituloEfectivo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTituloEfectivo.Location = new Point(24, 300);
        lblTituloEfectivo.Name = "lblTituloEfectivo";
        lblTituloEfectivo.Size = new Size(250, 24);
        lblTituloEfectivo.TabIndex = 24;
        lblTituloEfectivo.Text = "En efectivo";
        //
        // lblEfectivo
        //
        lblEfectivo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblEfectivo.Location = new Point(24, 324);
        lblEfectivo.Name = "lblEfectivo";
        lblEfectivo.Size = new Size(250, 40);
        lblEfectivo.TabIndex = 25;
        lblEfectivo.Text = "";
        //
        // lblTituloTransferencia
        //
        lblTituloTransferencia.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTituloTransferencia.Location = new Point(290, 300);
        lblTituloTransferencia.Name = "lblTituloTransferencia";
        lblTituloTransferencia.Size = new Size(250, 24);
        lblTituloTransferencia.TabIndex = 26;
        lblTituloTransferencia.Text = "Por transferencia";
        //
        // lblTransferencia
        //
        lblTransferencia.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTransferencia.Location = new Point(290, 324);
        lblTransferencia.Name = "lblTransferencia";
        lblTransferencia.Size = new Size(250, 40);
        lblTransferencia.TabIndex = 27;
        lblTransferencia.Text = "";
        //
        // lblTituloStockBajo
        //
        lblTituloStockBajo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTituloStockBajo.Location = new Point(24, 392);
        lblTituloStockBajo.Name = "lblTituloStockBajo";
        lblTituloStockBajo.Size = new Size(250, 24);
        lblTituloStockBajo.TabIndex = 28;
        lblTituloStockBajo.Text = "Productos con stock bajo";
        //
        // lblStockBajo
        //
        lblStockBajo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblStockBajo.Location = new Point(24, 416);
        lblStockBajo.Name = "lblStockBajo";
        lblStockBajo.Size = new Size(250, 40);
        lblStockBajo.TabIndex = 29;
        lblStockBajo.Text = "";
        //
        // lblTituloSolicitudes
        //
        lblTituloSolicitudes.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTituloSolicitudes.Location = new Point(290, 392);
        lblTituloSolicitudes.Name = "lblTituloSolicitudes";
        lblTituloSolicitudes.Size = new Size(250, 24);
        lblTituloSolicitudes.TabIndex = 30;
        lblTituloSolicitudes.Text = "Productos solicitados";
        //
        // lblSolicitudes
        //
        lblSolicitudes.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSolicitudes.Location = new Point(290, 416);
        lblSolicitudes.Name = "lblSolicitudes";
        lblSolicitudes.Size = new Size(250, 40);
        lblSolicitudes.TabIndex = 31;
        lblSolicitudes.Text = "";
        //
        // btnVerStockBajo
        //
        btnVerStockBajo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnVerStockBajo.Location = new Point(24, 464);
        btnVerStockBajo.Name = "btnVerStockBajo";
        btnVerStockBajo.Size = new Size(200, 40);
        btnVerStockBajo.TabIndex = 32;
        btnVerStockBajo.Text = "Ver stock bajo";
        btnVerStockBajo.Click += btnVerStockBajo_Click;
        //
        // btnVerSolicitudes
        //
        btnVerSolicitudes.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnVerSolicitudes.Location = new Point(290, 464);
        btnVerSolicitudes.Name = "btnVerSolicitudes";
        btnVerSolicitudes.Size = new Size(200, 40);
        btnVerSolicitudes.TabIndex = 33;
        btnVerSolicitudes.Text = "Ver solicitados";
        btnVerSolicitudes.Click += btnVerSolicitudes_Click;
        //
        // lblEstado
        //
        lblEstado.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblEstado.Location = new Point(24, 530);
        lblEstado.Name = "lblEstado";
        lblEstado.Size = new Size(900, 60);
        lblEstado.TabIndex = 34;
        lblEstado.Text = "";
        //
        // tmrInactividad
        //
        tmrInactividad.Interval = 5000;
        tmrInactividad.Tick += tmrInactividad_Tick;
        //
        // FrmPrincipal
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1200, 720);
        Controls.Add(pnlContenido);
        Controls.Add(pnlMenu);
        pnlMenu.Controls.Add(lblMarca);
        pnlMenu.Controls.Add(lblUsuario);
        pnlMenu.Controls.Add(btnPanel);
        pnlMenu.Controls.Add(btnCaja);
        pnlMenu.Controls.Add(btnCierreCaja);
        pnlMenu.Controls.Add(btnProductos);
        pnlMenu.Controls.Add(btnInventario);
        pnlMenu.Controls.Add(btnReportes);
        pnlMenu.Controls.Add(btnUsuarios);
        pnlMenu.Controls.Add(btnRespaldar);
        pnlMenu.Controls.Add(btnRestaurar);
        pnlMenu.Controls.Add(btnCerrarSesion);
        pnlContenido.Controls.Add(pnlPanel);
        pnlPanel.Controls.Add(lblTitulo);
        pnlPanel.Controls.Add(lblTituloTotal);
        pnlPanel.Controls.Add(lblTotalVendido);
        pnlPanel.Controls.Add(lblTituloNumeroVentas);
        pnlPanel.Controls.Add(lblNumeroVentas);
        pnlPanel.Controls.Add(lblTituloProductosVendidos);
        pnlPanel.Controls.Add(lblProductosVendidos);
        pnlPanel.Controls.Add(lblTituloGanancia);
        pnlPanel.Controls.Add(lblGanancia);
        pnlPanel.Controls.Add(lblTituloEfectivo);
        pnlPanel.Controls.Add(lblEfectivo);
        pnlPanel.Controls.Add(lblTituloTransferencia);
        pnlPanel.Controls.Add(lblTransferencia);
        pnlPanel.Controls.Add(lblTituloStockBajo);
        pnlPanel.Controls.Add(lblStockBajo);
        pnlPanel.Controls.Add(lblTituloSolicitudes);
        pnlPanel.Controls.Add(lblSolicitudes);
        pnlPanel.Controls.Add(btnVerStockBajo);
        pnlPanel.Controls.Add(btnVerSolicitudes);
        pnlPanel.Controls.Add(lblEstado);
        Font = new Font("Segoe UI", 10.5F);
        Name = "FrmPrincipal";
        Text = "SIGEMI";
        Load += FrmPrincipal_Load;
        FormClosing += FrmPrincipal_FormClosing;
        MinimumSize = new Size(1024, 700);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        pnlPanel.ResumeLayout(false);
        pnlContenido.ResumeLayout(false);
        pnlMenu.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private Panel pnlMenu;
    private Label lblMarca;
    private Label lblUsuario;
    private Button btnPanel;
    private Button btnCaja;
    private Button btnCierreCaja;
    private Button btnProductos;
    private Button btnInventario;
    private Button btnReportes;
    private Button btnUsuarios;
    private Button btnRespaldar;
    private Button btnRestaurar;
    private Button btnCerrarSesion;
    private Panel pnlContenido;
    private Panel pnlPanel;
    private Label lblTitulo;
    private Label lblTituloTotal;
    private Label lblTotalVendido;
    private Label lblTituloNumeroVentas;
    private Label lblNumeroVentas;
    private Label lblTituloProductosVendidos;
    private Label lblProductosVendidos;
    private Label lblTituloGanancia;
    private Label lblGanancia;
    private Label lblTituloEfectivo;
    private Label lblEfectivo;
    private Label lblTituloTransferencia;
    private Label lblTransferencia;
    private Label lblTituloStockBajo;
    private Label lblStockBajo;
    private Label lblTituloSolicitudes;
    private Label lblSolicitudes;
    private Button btnVerStockBajo;
    private Button btnVerSolicitudes;
    private Label lblEstado;
    private System.Windows.Forms.Timer tmrInactividad;
}
