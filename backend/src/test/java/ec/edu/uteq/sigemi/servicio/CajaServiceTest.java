package ec.edu.uteq.sigemi.servicio;

import static org.junit.jupiter.api.Assertions.assertArrayEquals;
import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.Mockito.lenient;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.verifyNoInteractions;
import static org.mockito.Mockito.when;

import ec.edu.uteq.sigemi.dto.CajaDTO;
import ec.edu.uteq.sigemi.dto.CierreCajaDTO;
import ec.edu.uteq.sigemi.modelo.Caja;
import ec.edu.uteq.sigemi.modelo.EstadoCaja;
import ec.edu.uteq.sigemi.modelo.Usuario;
import ec.edu.uteq.sigemi.repositorio.CajaRepository;
import ec.edu.uteq.sigemi.repositorio.UsuarioRepository;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Optional;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.context.ApplicationEventPublisher;
import org.springframework.test.util.ReflectionTestUtils;

@ExtendWith(MockitoExtension.class)
class CajaServiceTest {

    private static final Integer ID_USUARIO = 1;

    @Mock
    private CajaRepository cajaRepository;

    @Mock
    private UsuarioRepository usuarioRepository;

    @Mock
    private PdfService pdfService;

    @Mock
    private ApplicationEventPublisher eventos;

    @InjectMocks
    private CajaService cajaService;

    private Caja caja;

    @BeforeEach
    void preparar() {
        caja = new Caja();
        ReflectionTestUtils.setField(caja, "idCaja", 4);
        caja.setMontoInicial(new BigDecimal("20.00"));
        lenient().when(usuarioRepository.findById(ID_USUARIO)).thenReturn(Optional.of(new Usuario()));
        lenient().when(cajaRepository.calcularVentasTransferencia(4)).thenReturn(new BigDecimal("8.00"));
    }

    @Test
    void abrirCaja_sinCajaAbierta_empiezaConElMontoInicial() {
        when(cajaRepository.saveAndFlush(any())).thenAnswer(llamada -> llamada.getArgument(0));

        CajaDTO abierta = cajaService.abrirCaja(new BigDecimal("20.00"), ID_USUARIO);

        assertEquals(EstadoCaja.ABIERTA, abierta.getEstadoCaja());
        assertEquals(new BigDecimal("20.00"), abierta.getEfectivoAcumulado());
    }

    @Test
    void abrirCaja_yaHayUnaDeHoy_lanzaReglaNegocio() {
        when(cajaRepository.findByEstadoCaja(EstadoCaja.ABIERTA)).thenReturn(Optional.of(caja));

        ReglaNegocioException error = assertThrows(ReglaNegocioException.class,
                () -> cajaService.abrirCaja(BigDecimal.TEN, ID_USUARIO));

        assertEquals("Ya hay una caja abierta", error.getMessage());
    }

    @Test
    void abrirCaja_quedoAbiertaLaDeOtroDia_diceCualFaltaCerrar() {
        caja.setFechaApertura(LocalDateTime.of(2026, 12, 3, 8, 0));
        when(cajaRepository.findByEstadoCaja(EstadoCaja.ABIERTA)).thenReturn(Optional.of(caja));

        ReglaNegocioException error = assertThrows(ReglaNegocioException.class,
                () -> cajaService.abrirCaja(BigDecimal.TEN, ID_USUARIO));

        assertEquals("Falta cerrar la caja del 03/12/2026; avise al Administrador", error.getMessage());
    }

    @Test
    void consultarCajaAbierta_segunHayaCaja_traeElEfectivoAcumuladoONada() {
        assertTrue(cajaService.consultarCajaAbierta().isEmpty());

        when(cajaRepository.findByEstadoCaja(EstadoCaja.ABIERTA)).thenReturn(Optional.of(caja));
        when(cajaRepository.calcularEfectivoEsperado(4)).thenReturn(new BigDecimal("31.50"));

        assertEquals(new BigDecimal("31.50"), cajaService.consultarCajaAbierta().orElseThrow().getEfectivoAcumulado());
    }

    @Test
    void obtenerCajaAbierta_sinCaja_pideAbrirla() {
        ReglaNegocioException error = assertThrows(ReglaNegocioException.class, cajaService::obtenerCajaAbierta);

        assertEquals("Abra la caja para vender", error.getMessage());
    }

    @Test
    void cerrarCaja_faltaUnDolar_muestraLaDiferenciaYAvisaElCierre() {
        when(cajaRepository.findByEstadoCaja(EstadoCaja.ABIERTA)).thenReturn(Optional.of(caja));
        when(cajaRepository.saveAndFlush(caja)).thenAnswer(llamada -> simularCalculoDeLaBase());

        CierreCajaDTO cierre = cajaService.cerrarCaja(new BigDecimal("154.50"), ID_USUARIO);

        assertEquals(new BigDecimal("-1.00"), cierre.getDiferencia());
        assertEquals(new BigDecimal("135.50"), cierre.getVentasEfectivo());
        assertEquals(new BigDecimal("8.00"), cierre.getVentasTransferencia());
        verify(eventos).publishEvent(new CajaCerradaEvent(4, cierre.getFechaCierre()));
    }

    @Test
    void cerrarCaja_sinCajaAbierta_lanzaReglaNegocio() {
        assertThrows(ReglaNegocioException.class, () -> cajaService.cerrarCaja(BigDecimal.TEN, ID_USUARIO));
        verifyNoInteractions(eventos);
    }

    @Test
    void generarComprobanteCierre_cajaCerrada_devuelveElPdf() {
        simularCalculoDeLaBase().setEstadoCaja(EstadoCaja.CERRADA);
        caja.setEfectivoContado(new BigDecimal("155.50"));
        when(cajaRepository.findById(4)).thenReturn(Optional.of(caja));
        when(pdfService.generarComprobanteCierre(any())).thenReturn(new byte[] {1, 2});

        assertArrayEquals(new byte[] {1, 2}, cajaService.generarComprobanteCierre(4));
    }

    @Test
    void generarComprobanteCierre_cajaAbiertaOInexistente_lanzaError() {
        when(cajaRepository.findById(4)).thenReturn(Optional.of(caja));
        when(cajaRepository.findById(5)).thenReturn(Optional.empty());

        assertThrows(ReglaNegocioException.class, () -> cajaService.generarComprobanteCierre(4));
        assertThrows(RecursoNoEncontradoException.class, () -> cajaService.generarComprobanteCierre(5));
    }

    /** El efectivo esperado y la fecha los escribe la base al cerrar (A9, F07). */
    private Caja simularCalculoDeLaBase() {
        ReflectionTestUtils.setField(caja, "efectivoEsperado", new BigDecimal("155.50"));
        ReflectionTestUtils.setField(caja, "fechaCierre", LocalDateTime.of(2026, 12, 25, 20, 0));
        return caja;
    }
}
