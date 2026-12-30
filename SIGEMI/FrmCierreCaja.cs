using SIGEMI.Entidades.DTO;
using SIGEMI.Negocio;

namespace SIGEMI;

/// <summary>Cierre de la caja y comprobante (módulo 14.7, RF-23 y RF-28).</summary>
public partial class FrmCierreCaja : Form
{
    private readonly CajaService _cajaService;
    private CajaAbiertaDTO? _caja;
    private CierreCajaDTO? _cierre;

    public FrmCierreCaja(SesionActual sesion)
    {
        InitializeComponent();
        Estilo.Aplicar(this, btnCerrar);
        Estilo.Titulo(lblTitulo);
        Estilo.Etiqueta(lblDiferencia, 20F);
        nudContado.Font = new Font(Font.FontFamily, 18F);
        lblRespaldo.ForeColor = Estilo.Aviso;
        _cajaService = new CajaService(sesion);
    }

    private void FrmCierreCaja_Load(object? sender, EventArgs e) => CargarCaja();

    private void nudContado_ValueChanged(object? sender, EventArgs e) => MostrarDiferencia();

    private void btnCerrar_Click(object? sender, EventArgs e) => CerrarCaja();

    private void btnComprobante_Click(object? sender, EventArgs e) => GuardarComprobante();

    private void CargarCaja() => Dialogos.Intentar(() =>
    {
        _caja = _cajaService.ConsultarCajaAbierta();
        btnCerrar.Enabled = _caja is not null;
        nudContado.Enabled = _caja is not null;
        btnComprobante.Enabled = false;
        if (_caja is null)
        {
            lblMensaje.Text = "No hay una caja abierta.";
            return;
        }
        lblMensaje.Text = "Cuente el dinero de la caja y escriba el total.";
        lblApertura.Text = $"{_caja.FechaApertura:dd/MM/yyyy HH:mm}";
        lblMontoInicial.Text = $"{_caja.MontoInicial:C2}";
        lblVentasEfectivo.Text = $"{_caja.EfectivoAcumulado - _caja.MontoInicial:C2}";
        lblEsperado.Text = $"{_caja.EfectivoAcumulado:C2}";
        nudContado.Select();
    });

    private void MostrarDiferencia()
    {
        if (_caja is not null)
        {
            lblDiferencia.Text = Describir(nudContado.Value - _caja.EfectivoAcumulado);
        }
    }

    private static string Describir(decimal diferencia) => diferencia switch
    {
        < 0m => $"Falta {-diferencia:C2}",
        > 0m => $"Sobra {diferencia:C2}",
        _ => "Sin diferencia"
    };

    private void CerrarCaja()
    {
        // Lee el valor aunque el cursor siga en el cuadro
        decimal contado = nudContado.Value;
        MostrarDiferencia();
        if (!Dialogos.Confirmar($"¿Cerrar la caja con {contado:C2} contados? {lblDiferencia.Text}. "
            + "No se podrá modificar."))
        {
            return;
        }
        lblMensaje.Text = "Cerrando la caja y generando el respaldo…";
        lblMensaje.Refresh();
        if (!Dialogos.Intentar(() => _cierre = _cajaService.CerrarCaja(contado)))
        {
            CargarCaja();
            return;
        }

        // El resultado definitivo es el de la base, que incluye las ventas confirmadas hasta el cierre
        lblMensaje.Text = $"La caja se cerró a las {_cierre!.FechaCierre:HH:mm}.";
        lblEsperado.Text = $"{_cierre.EfectivoEsperado:C2}";
        lblVentasEfectivo.Text = $"{_cierre.EfectivoEsperado - _cierre.MontoInicial:C2}";
        lblDiferencia.Text = Describir(_cierre.Diferencia);
        lblRespaldo.Text = _cierre.AvisoRespaldo ?? "El respaldo se guardó en esta computadora y en la memoria USB.";
        nudContado.Enabled = false;
        btnCerrar.Enabled = false;
        btnComprobante.Enabled = true;
        btnComprobante.Focus();
    }

    private void GuardarComprobante()
    {
        if (_cierre is not CierreCajaDTO cierre)
        {
            return;
        }
        byte[] pdf = [];
        if (Dialogos.Intentar(() => pdf = _cajaService.GenerarComprobante(cierre)))
        {
            Dialogos.GuardarPdf(pdf, $"Cierre_caja_{cierre.IdCaja}_{cierre.FechaCierre:yyyyMMdd}.pdf");
        }
    }
}
