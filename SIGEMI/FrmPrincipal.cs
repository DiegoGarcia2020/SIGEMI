using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;
using SIGEMI.Negocio;

namespace SIGEMI;

/// <summary>
/// Menú según el rol, panel del día, respaldo e inactividad (módulo 14.2; RF-02, RF-03, RF-24, RF-28, RF-29).
/// </summary>
public partial class FrmPrincipal : Form
{
    private readonly SesionActual _sesion;
    private readonly AccesoService _accesoService;
    private readonly ReporteService _reporteService;
    private readonly RespaldoService _respaldoService;
    private readonly FiltroActividad _filtro;
    private Form? _abierto;

    public FrmPrincipal(SesionActual sesion)
    {
        InitializeComponent();
        Estilo.Aplicar(this);
        Estilo.Titulo(lblTitulo);
        Estilo.Etiqueta(lblTotalVendido, 34F);
        foreach (Label cifra in new[]
        {
            lblNumeroVentas, lblProductosVendidos, lblGanancia, lblEfectivo, lblTransferencia,
            lblStockBajo, lblSolicitudes
        })
        {
            Estilo.Tamano(cifra, 18F);
        }
        AplicarEstiloDelMenu();
        _sesion = sesion;
        _accesoService = new AccesoService(sesion);
        _reporteService = new ReporteService(sesion);
        _respaldoService = new RespaldoService(sesion);
        _filtro = new FiltroActividad(sesion);
    }

    private void FrmPrincipal_Load(object? sender, EventArgs e)
    {
        Application.AddMessageFilter(_filtro);
        tmrInactividad.Start();
        MostrarMenuSegunRol();
    }

    private void FrmPrincipal_FormClosing(object? sender, FormClosingEventArgs e)
    {
        // Con la sesión ya cerrada no se pregunta: la venta sin confirmar se descarta (RF-02)
        if (_sesion.Usuario is not null && e.CloseReason == CloseReason.UserClosing && !PuedeDejarLaVenta())
        {
            e.Cancel = true;
            return;
        }
        tmrInactividad.Stop();
        Application.RemoveMessageFilter(_filtro);
        _abierto?.Dispose();
    }

    private void btnPanel_Click(object? sender, EventArgs e) => CargarPanel();

    private void btnCaja_Click(object? sender, EventArgs e) => Abrir(() => new FrmCaja(_sesion), btnCaja);

    private void btnCierreCaja_Click(object? sender, EventArgs e) =>
        Abrir(() => new FrmCierreCaja(_sesion), btnCierreCaja);

    private void btnProductos_Click(object? sender, EventArgs e) =>
        Abrir(() => new FrmProductos(_sesion), btnProductos);

    private void btnInventario_Click(object? sender, EventArgs e) =>
        Abrir(() => new FrmInventario(_sesion), btnInventario);

    private void btnReportes_Click(object? sender, EventArgs e) => Abrir(() => new FrmReportes(_sesion), btnReportes);

    private void btnUsuarios_Click(object? sender, EventArgs e) => Abrir(() => new FrmUsuarios(_sesion), btnUsuarios);

    private void btnRespaldar_Click(object? sender, EventArgs e) => Respaldar();

    private void btnRestaurar_Click(object? sender, EventArgs e) => Restaurar();

    private void btnCerrarSesion_Click(object? sender, EventArgs e)
    {
        if (PuedeDejarLaVenta())
        {
            CerrarSesion();
        }
    }

    private void btnVerStockBajo_Click(object? sender, EventArgs e) =>
        Abrir(() => new FrmInventario(_sesion, PestanaInventario.StockBajo), btnInventario);

    private void btnVerSolicitudes_Click(object? sender, EventArgs e) =>
        Abrir(() => new FrmInventario(_sesion, PestanaInventario.Solicitados), btnInventario);

    private void tmrInactividad_Tick(object? sender, EventArgs e) => RevisarInactividad();

    private void MostrarMenuSegunRol()
    {
        Usuario usuario = _sesion.ExigirSesion();
        bool administrador = usuario.EsAdministrador();
        lblUsuario.Text = $"{usuario.NombreCompleto}\n{(administrador ? "Administrador" : "Cajero")}";
        foreach (Button boton in new[]
        {
            btnPanel, btnCierreCaja, btnInventario, btnReportes, btnUsuarios, btnRespaldar, btnRestaurar
        })
        {
            boton.Visible = administrador;
        }

        if (administrador)
        {
            CargarPanel();
        }
        else
        {
            pnlPanel.Visible = false;
            btnCaja.Top = btnPanel.Top;
            btnProductos.Top = btnCaja.Bottom + 2;
            Abrir(() => new FrmCaja(_sesion), btnCaja);
        }
    }

    private void CargarPanel()
    {
        if (!CerrarAbierto())
        {
            return;
        }
        Marcar(btnPanel);
        pnlPanel.Visible = true;
        Dialogos.Intentar(() =>
        {
            PanelDTO panel = _reporteService.ObtenerPanelDelDia();
            lblTotalVendido.Text = $"{panel.TotalVendido:C2}";
            lblNumeroVentas.Text = $"{panel.NumeroVentas}";
            lblProductosVendidos.Text = $"{panel.ProductosVendidos}";
            lblGanancia.Text = $"{panel.Ganancia:C2}";
            lblEfectivo.Text = $"{panel.TotalEfectivo:C2}";
            lblTransferencia.Text = $"{panel.TotalTransferencia:C2}";
            lblStockBajo.Text = $"{panel.ProductosStockBajo}";
            lblStockBajo.ForeColor = panel.ProductosStockBajo > 0 ? Estilo.Aviso : Estilo.Texto;
            lblSolicitudes.Text = $"{panel.SolicitudesPendientes}";
        });
    }

    private void RevisarInactividad()
    {
        if (!_sesion.HaVencido())
        {
            return;
        }
        // Primero las ventanas auxiliares que estén abiertas encima
        foreach (Form ventana in Application.OpenForms.Cast<Form>().Where(v => v != this && v.Modal).ToList())
        {
            ventana.Close();
        }
        CerrarSesion();
    }

    private void CerrarSesion()
    {
        _accesoService.CerrarSesion();
        Close();
    }

    private void Respaldar() => Dialogos.Intentar(() =>
    {
        MostrarEstado("Generando el respaldo…");
        try
        {
            ResultadoRespaldoDTO resultado = _respaldoService.GenerarRespaldo();
            Dialogos.Informar(resultado.CopiaEnUsb
                ? "El respaldo se guardó en esta computadora y en la memoria USB."
                : "El respaldo se guardó solo en esta computadora. Conecte la memoria USB y respalde otra vez.");
        }
        finally
        {
            MostrarEstado("");
        }
    });

    private void Restaurar() => Dialogos.Intentar(() =>
    {
        if (!PuedeDejarLaVenta())
        {
            return;
        }
        using var ventana = new FrmRestaurar(_respaldoService.ListarRespaldos());
        if (ventana.ShowDialog(this) != DialogResult.OK || ventana.Elegido is not RespaldoDTO respaldo
            || !Dialogos.Confirmar($"Se usará el respaldo del {respaldo.Fecha:dd/MM/yyyy HH:mm}. Los datos registrados "
                + "después se perderán. ¿Continuar?")
            || !Dialogos.Confirmar("Última confirmación: ¿restaurar ahora? "
                + "Al terminar deberá iniciar sesión otra vez."))
        {
            return;
        }

        MostrarEstado("Restaurando. No apague la computadora ni cierre SIGEMI…");
        try
        {
            _respaldoService.RestaurarRespaldo(respaldo.Ruta);
        }
        finally
        {
            MostrarEstado("");
        }
        Dialogos.Informar("El respaldo se restauró. Inicie sesión para continuar.");
        CerrarSesion();
    });

    private void Abrir(Func<Form> crear, Button boton)
    {
        if (!CerrarAbierto())
        {
            return;
        }
        Dialogos.Intentar(() =>
        {
            _abierto = crear();
            _abierto.TopLevel = false;
            _abierto.FormBorderStyle = FormBorderStyle.None;
            _abierto.Dock = DockStyle.Fill;
            pnlPanel.Visible = false;
            pnlContenido.Controls.Add(_abierto);
            _abierto.Show();
            _abierto.Select();
            Marcar(boton);
        });
    }

    private bool CerrarAbierto()
    {
        if (!PuedeDejarLaVenta())
        {
            return false;
        }
        _abierto?.Dispose();
        _abierto = null;
        return true;
    }

    private bool PuedeDejarLaVenta() => _abierto is not FrmCaja { TieneVentaSinConfirmar: true }
        || Dialogos.Confirmar("Hay una venta sin confirmar. ¿Descartarla?");

    private void MostrarEstado(string texto)
    {
        lblUsuario.Text = texto.Length > 0 ? texto : $"{_sesion.Usuario?.NombreCompleto}\nAdministrador";
        lblUsuario.Refresh();
    }

    private void AplicarEstiloDelMenu()
    {
        pnlMenu.BackColor = Estilo.Verde;
        lblMarca.ForeColor = Color.White;
        lblUsuario.ForeColor = Color.White;
        Estilo.Tamano(lblMarca, 18F);
        foreach (Button boton in pnlMenu.Controls.OfType<Button>())
        {
            boton.TextAlign = ContentAlignment.MiddleLeft;
            boton.FlatAppearance.BorderSize = 0;
        }
        Marcar(btnPanel);
    }

    private void Marcar(Button elegido)
    {
        foreach (Button boton in pnlMenu.Controls.OfType<Button>())
        {
            boton.BackColor = boton == elegido ? Estilo.VerdeClaro : Estilo.Verde;
            boton.ForeColor = boton == elegido ? Estilo.Verde : Color.White;
        }
    }
}
