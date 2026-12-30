namespace SIGEMI;

partial class FrmTicket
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
        lblLocal = new Label();
        lblDatos = new Label();
        dgvLineas = new DataGridView();
        lblTotal = new Label();
        lblPago = new Label();
        lblCambio = new Label();
        lblLeyenda = new Label();
        btnCerrar = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvLineas).BeginInit();
        SuspendLayout();
        //
        // lblLocal
        //
        lblLocal.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblLocal.Location = new Point(20, 14);
        lblLocal.Name = "lblLocal";
        lblLocal.Size = new Size(420, 34);
        lblLocal.TabIndex = 0;
        lblLocal.Text = "";
        lblLocal.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblDatos
        //
        lblDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblDatos.Location = new Point(20, 50);
        lblDatos.Name = "lblDatos";
        lblDatos.Size = new Size(420, 48);
        lblDatos.TabIndex = 1;
        lblDatos.Text = "";
        lblDatos.TextAlign = ContentAlignment.MiddleCenter;
        //
        // dgvLineas
        //
        dgvLineas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvLineas.Location = new Point(20, 104);
        dgvLineas.Name = "dgvLineas";
        dgvLineas.Size = new Size(420, 280);
        dgvLineas.TabIndex = 2;
        //
        // lblTotal
        //
        lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblTotal.Location = new Point(20, 392);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(420, 30);
        lblTotal.TabIndex = 3;
        lblTotal.Text = "";
        lblTotal.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblPago
        //
        lblPago.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblPago.Location = new Point(20, 422);
        lblPago.Name = "lblPago";
        lblPago.Size = new Size(420, 28);
        lblPago.TabIndex = 4;
        lblPago.Text = "";
        lblPago.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblCambio
        //
        lblCambio.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblCambio.Location = new Point(20, 454);
        lblCambio.Name = "lblCambio";
        lblCambio.Size = new Size(420, 56);
        lblCambio.TabIndex = 5;
        lblCambio.Text = "";
        lblCambio.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblLeyenda
        //
        lblLeyenda.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblLeyenda.Location = new Point(20, 516);
        lblLeyenda.Name = "lblLeyenda";
        lblLeyenda.Size = new Size(420, 26);
        lblLeyenda.TabIndex = 6;
        lblLeyenda.Text = "Documento no tributario";
        lblLeyenda.TextAlign = ContentAlignment.MiddleCenter;
        //
        // btnCerrar
        //
        btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnCerrar.Location = new Point(120, 552);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(220, 50);
        btnCerrar.TabIndex = 7;
        btnCerrar.Text = "Siguiente venta (Enter)";
        btnCerrar.DialogResult = DialogResult.OK;
        //
        // FrmTicket
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(460, 620);
        Controls.Add(btnCerrar);
        Controls.Add(lblLeyenda);
        Controls.Add(lblCambio);
        Controls.Add(lblPago);
        Controls.Add(lblTotal);
        Controls.Add(dgvLineas);
        Controls.Add(lblDatos);
        Controls.Add(lblLocal);
        AcceptButton = btnCerrar;
        CancelButton = btnCerrar;
        Font = new Font("Segoe UI", 10.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        Name = "FrmTicket";
        Text = "Ticket de venta";
        ((System.ComponentModel.ISupportInitialize)dgvLineas).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblLocal;
    private Label lblDatos;
    private DataGridView dgvLineas;
    private Label lblTotal;
    private Label lblPago;
    private Label lblCambio;
    private Label lblLeyenda;
    private Button btnCerrar;
}
