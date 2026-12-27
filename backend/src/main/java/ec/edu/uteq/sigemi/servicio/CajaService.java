package ec.edu.uteq.sigemi.servicio;

import ec.edu.uteq.sigemi.dto.CajaDTO;
import ec.edu.uteq.sigemi.dto.CierreCajaDTO;
import ec.edu.uteq.sigemi.modelo.Caja;
import ec.edu.uteq.sigemi.modelo.EstadoCaja;
import ec.edu.uteq.sigemi.modelo.Usuario;
import ec.edu.uteq.sigemi.repositorio.CajaRepository;
import ec.edu.uteq.sigemi.repositorio.UsuarioRepository;
import java.math.BigDecimal;
import java.time.LocalDate;
import java.util.Optional;
import lombok.RequiredArgsConstructor;
import org.springframework.context.ApplicationEventPublisher;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Propagation;
import org.springframework.transaction.annotation.Transactional;

/** Apertura, consulta y cierre de la caja (VC-1 y VC-7). */
@Service
@RequiredArgsConstructor
public class CajaService {

    private final CajaRepository cajaRepository;
    private final UsuarioRepository usuarioRepository;
    private final PdfService pdfService;
    private final ApplicationEventPublisher eventos;

    /** Abre la caja con el monto inicial; solo puede haber una abierta (RF-22, RN-08). */
    @Transactional
    public CajaDTO abrirCaja(BigDecimal montoInicial, Integer idUsuario) {
        cajaRepository.findByEstadoCaja(EstadoCaja.ABIERTA).ifPresent(CajaService::rechazarApertura);
        Caja caja = new Caja();
        caja.setUsuarioApertura(buscarUsuario(idUsuario));
        caja.setMontoInicial(montoInicial);
        return convertirADto(cajaRepository.saveAndFlush(caja), montoInicial);
    }

    /** Caja abierta con su efectivo acumulado, o vacío si no hay ninguna (RF-22). No la bloquea. */
    @Transactional(readOnly = true)
    public Optional<CajaDTO> consultarCajaAbierta() {
        return cajaRepository.findByEstadoCaja(EstadoCaja.ABIERTA)
                .map(caja -> convertirADto(caja, cajaRepository.calcularEfectivoEsperado(caja.getIdCaja())));
    }

    /**
     * Bloquea la caja abierta para vender o anular (A11, C8). Se llama antes de bloquear los productos.
     *
     * @throws ReglaNegocioException si no hay una caja abierta (RN-08)
     */
    @Transactional(propagation = Propagation.MANDATORY)
    public Caja obtenerCajaAbierta() {
        return cajaRepository.bloquearCajaAbierta()
                .orElseThrow(() -> new ReglaNegocioException("Abra la caja para vender"));
    }

    /** Cierra la caja abierta; la base calcula el efectivo esperado (RF-23; A9, F07). */
    @Transactional
    public CierreCajaDTO cerrarCaja(BigDecimal efectivoContado, Integer idUsuario) {
        Caja caja = cajaRepository.findByEstadoCaja(EstadoCaja.ABIERTA)
                .orElseThrow(() -> new ReglaNegocioException("No hay una caja abierta"));
        caja.setUsuarioCierre(buscarUsuario(idUsuario));
        caja.setEfectivoContado(efectivoContado);
        caja.setEstadoCaja(EstadoCaja.CERRADA);
        // Espera a las ventas en curso. Si otra persona ya la cerró, la base rechaza el cambio.
        cajaRepository.saveAndFlush(caja);
        eventos.publishEvent(new CajaCerradaEvent(caja.getIdCaja(), caja.getFechaCierre()));
        return convertirACierre(caja);
    }

    /** Comprobante en PDF de una caja cerrada (RF-23). */
    @Transactional(readOnly = true)
    public byte[] generarComprobanteCierre(Integer idCaja) {
        Caja caja = cajaRepository.findById(idCaja)
                .orElseThrow(() -> new RecursoNoEncontradoException("La caja no existe"));
        if (caja.estaAbierta()) {
            throw new ReglaNegocioException("La caja todavía no se ha cerrado");
        }
        return pdfService.generarComprobanteCierre(convertirACierre(caja));
    }

    private static void rechazarApertura(Caja abierta) {
        LocalDate dia = abierta.getFechaApertura().toLocalDate();
        if (dia.isBefore(LocalDate.now())) {
            throw new ReglaNegocioException(
                    "Falta cerrar la caja del %s; avise al Administrador".formatted(dia.format(Formato.FECHA)));
        }
        throw new ReglaNegocioException("Ya hay una caja abierta");
    }

    private Usuario buscarUsuario(Integer idUsuario) {
        return usuarioRepository.findById(idUsuario)
                .orElseThrow(() -> new RecursoNoEncontradoException("El usuario no existe"));
    }

    private static CajaDTO convertirADto(Caja caja, BigDecimal efectivoAcumulado) {
        return new CajaDTO(
                caja.getIdCaja(),
                caja.getFechaApertura(),
                caja.getMontoInicial(),
                caja.getEstadoCaja(),
                efectivoAcumulado);
    }

    private CierreCajaDTO convertirACierre(Caja caja) {
        return new CierreCajaDTO(
                caja.getIdCaja(),
                caja.getFechaApertura(),
                caja.getFechaCierre(),
                caja.getMontoInicial(),
                caja.getEfectivoEsperado().subtract(caja.getMontoInicial()),
                cajaRepository.calcularVentasTransferencia(caja.getIdCaja()),
                caja.getEfectivoEsperado(),
                caja.getEfectivoContado(),
                caja.getDiferencia());
    }
}
