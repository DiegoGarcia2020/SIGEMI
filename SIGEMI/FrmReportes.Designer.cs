namespace SIGEMI;

partial class FrmReportes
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
        lblTipo = new Label();
        cboTipo = new ComboBox();
        lblDesde = new Label();
        dtpDesde = new DateTimePicker();
        lblHasta = new Label();
        dtpHasta = new DateTimePicker();
        btnVer = new Button();
        btnPdf = new Button();
        lblTotal = new Label();
        dgvDatos = new DataGridView();
        lblBajas = new Label();
        dgvBajas = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvBajas).BeginInit();
        SuspendLayout();
        //
        // lblTipo
        //
        lblTipo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTipo.Location = new Point(20, 12);
        lblTipo.Name = "lblTipo";
        lblTipo.Size = new Size(240, 24);
        lblTipo.TabIndex = 0;
        lblTipo.Text = "&Reporte";
        //
        // cboTipo
        //
        cboTipo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        cboTipo.Location = new Point(20, 38);
        cboTipo.Name = "cboTipo";
        cboTipo.Size = new Size(210, 30);
        cboTipo.TabIndex = 1;
        cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTipo.SelectedIndexChanged += cboTipo_SelectedIndexChanged;
        //
        // lblDesde
        //
        lblDesde.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblDesde.Location = new Point(242, 12);
        lblDesde.Name = "lblDesde";
        lblDesde.Size = new Size(140, 24);
        lblDesde.TabIndex = 2;
        lblDesde.Text = "&Desde";
        //
        // dtpDesde
        //
        dtpDesde.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        dtpDesde.Location = new Point(242, 38);
        dtpDesde.Name = "dtpDesde";
        dtpDesde.Size = new Size(125, 30);
        dtpDesde.TabIndex = 3;
        dtpDesde.Format = DateTimePickerFormat.Short;
        //
        // lblHasta
        //
        lblHasta.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblHasta.Location = new Point(379, 12);
        lblHasta.Name = "lblHasta";
        lblHasta.Size = new Size(140, 24);
        lblHasta.TabIndex = 4;
        lblHasta.Text = "&Hasta";
        //
        // dtpHasta
        //
        dtpHasta.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        dtpHasta.Location = new Point(379, 38);
        dtpHasta.Name = "dtpHasta";
        dtpHasta.Size = new Size(125, 30);
        dtpHasta.TabIndex = 5;
        dtpHasta.Format = DateTimePickerFormat.Short;
        //
        // btnVer
        //
        btnVer.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnVer.Location = new Point(516, 30);
        btnVer.Name = "btnVer";
        btnVer.Size = new Size(130, 42);
        btnVer.TabIndex = 6;
        btnVer.Text = "&Ver reporte";
        btnVer.Click += btnVer_Click;
        //
        // btnPdf
        //
        btnPdf.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnPdf.Location = new Point(656, 30);
        btnPdf.Name = "btnPdf";
        btnPdf.Size = new Size(130, 42);
        btnPdf.TabIndex = 7;
        btnPdf.Text = "Guardar &PDF";
        btnPdf.Click += btnPdf_Click;
        //
        // lblTotal
        //
        lblTotal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTotal.Location = new Point(20, 82);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(560, 52);
        lblTotal.TabIndex = 8;
        lblTotal.Text = "";
        //
        // dgvDatos
        //
        dgvDatos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvDatos.Location = new Point(20, 142);
        dgvDatos.Name = "dgvDatos";
        dgvDatos.Size = new Size(960, 360);
        dgvDatos.TabIndex = 9;
        //
        // lblBajas
        //
        lblBajas.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblBajas.Location = new Point(20, 512);
        lblBajas.Name = "lblBajas";
        lblBajas.Size = new Size(600, 26);
        lblBajas.TabIndex = 10;
        lblBajas.Text = "Bajas del mes";
        //
        // dgvBajas
        //
        dgvBajas.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvBajas.Location = new Point(20, 540);
        dgvBajas.Name = "dgvBajas";
        dgvBajas.Size = new Size(960, 124);
        dgvBajas.TabIndex = 11;
        //
        // FrmReportes
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1000, 680);
        Controls.Add(dgvBajas);
        Controls.Add(lblBajas);
        Controls.Add(dgvDatos);
        Controls.Add(lblTotal);
        Controls.Add(btnPdf);
        Controls.Add(btnVer);
        Controls.Add(dtpHasta);
        Controls.Add(lblHasta);
        Controls.Add(dtpDesde);
        Controls.Add(lblDesde);
        Controls.Add(cboTipo);
        Controls.Add(lblTipo);
        Font = new Font("Segoe UI", 10.5F);
        Name = "FrmReportes";
        Text = "Reportes";
        Load += FrmReportes_Load;
        ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvBajas).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTipo;
    private ComboBox cboTipo;
    private Label lblDesde;
    private DateTimePicker dtpDesde;
    private Label lblHasta;
    private DateTimePicker dtpHasta;
    private Button btnVer;
    private Button btnPdf;
    private Label lblTotal;
    private DataGridView dgvDatos;
    private Label lblBajas;
    private DataGridView dgvBajas;
}
