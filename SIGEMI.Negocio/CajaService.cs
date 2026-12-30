using Microsoft.Data.SqlClient;
using SIGEMI.Datos;
using SIGEMI.Entidades;
using SIGEMI.Entidades.DTO;

namespace SIGEMI.Negocio;

/// <summary>Apertura y cierre de la caja, con su comprobante y su respaldo (RF-22, RF-23, RF-28).</summary>
public class CajaService(SesionActual sesion, ConexionBD conexion, RespaldoService respaldoService)
{
    private readonly SesionActual _sesion = sesion;
    private readonly ConexionBD _conexion = conexion;
    private readonly CajaDAO _cajaDAO = new(conexion);
    private readonly RespaldoService _respaldoService = respaldoService;
    private readonly PdfService _pdfService = new(conexion.Configuracion);

    public CajaService(SesionActual sesion) : this(sesion, new ConexionBD(Configuracion.Cargar()))
    {
    }

    public CajaService(SesionActual sesion, ConexionBD conexion)
        : this(sesion, conexion, new RespaldoService(sesion, conexion))
    {
    }

    /// <summary>Devuelve la caja abierta con su efectivo acumulado, o nulo si no hay (RF-16, RF-22).</summary>
    public CajaAbiertaDTO? ConsultarCajaAbierta()
    {
        _sesion.ExigirSesion();
        Caja? caja = _cajaDAO.ObtenerAbierta();
        return caja is null ? null : new CajaAbiertaDTO
        {
            IdCaja = caja.IdCaja,
            FechaApertura = caja.FechaApertura,
            MontoInicial = caja.MontoInicial,
            EfectivoAcumulado = _cajaDAO.ObtenerEfectivoEsperado(caja.IdCaja),
            DeUnDiaAnterior = caja.EsDeUnDiaAnterior()
        };
    }

    /// <summary>Abre la caja del día. Solo puede haber una abierta (RF-22, RN-08).</summary>
    public void AbrirCaja(decimal montoInicial)
    {
        Usuario usuario = _sesion.ExigirSesion();
        Validacion.Monto(montoInicial, "el monto inicial");
        try
        {
            _cajaDAO.Abrir(new Caja { UsuarioApertura = usuario, MontoInicial = montoInicial });
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
    }

    /// <summary>Cierra la caja y genera el respaldo. Si este falla, el cierre se conserva (RF-23, RF-28).</summary>
    public CierreCajaDTO CerrarCaja(decimal efectivoContado)
    {
        Usuario administrador = _sesion.ExigirAdministrador();
        Validacion.Monto(efectivoContado, "el efectivo contado");
        CierreCajaDTO cierre;
        try
        {
            Caja abierta = _cajaDAO.ObtenerAbierta() ?? throw new ReglaNegocioException("No hay una caja abierta.");
            using SqlConnection conexion = _conexion.Abrir();
            using SqlTransaction tx = conexion.BeginTransaction();
            decimal esperado = _cajaDAO.Cerrar(abierta.IdCaja, administrador.IdUsuario, efectivoContado, tx);

            // Todo se lee antes del Commit: después, un error haría creer que la caja no se cerró (RTF-14, H03)
            cierre = CrearCierre(abierta, esperado, efectivoContado);
            tx.Commit();
        }
        catch (SqlException error)
        {
            throw ConexionBD.Traducir(error);
        }
        cierre.AvisoRespaldo = Respaldar();
        return cierre;
    }

    /// <summary>Genera el comprobante del cierre en PDF (RF-23).</summary>
    public byte[] GenerarComprobante(CierreCajaDTO cierre)
    {
        _sesion.ExigirAdministrador();
        return _pdfService.GenerarComprobanteCierre(cierre);
    }

    private CierreCajaDTO CrearCierre(Caja caja, decimal esperado, decimal contado) => new()
    {
        IdCaja = caja.IdCaja,
        FechaApertura = caja.FechaApertura,
        FechaCierre = DateTime.Now,
        MontoInicial = caja.MontoInicial,
        VentasTransferencia = _cajaDAO.SumarTransferencias(caja.IdCaja),
        EfectivoEsperado = esperado,
        EfectivoContado = contado,
        Diferencia = contado - esperado
    };

    // Devuelve el aviso para el usuario, o nulo si el respaldo y su copia terminaron bien
    private string? Respaldar()
    {
        try
        {
            return _respaldoService.GenerarRespaldo().CopiaEnUsb
                ? null
                : "El respaldo se guardó solo en esta computadora. Conecte la memoria USB y genere otro respaldo.";
        }
        catch (ReglaNegocioException error)
        {
            return "La caja se cerró, pero falló el respaldo. " + error.Message;
        }
    }
}
