package ec.edu.uteq.sigemi.servicio;

import static org.junit.jupiter.api.Assertions.assertDoesNotThrow;
import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.Mockito.doAnswer;
import static org.mockito.Mockito.doThrow;
import static org.mockito.Mockito.inOrder;
import static org.mockito.Mockito.lenient;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

import ec.edu.uteq.sigemi.dto.RespaldoDTO;
import ec.edu.uteq.sigemi.modelo.Caja;
import ec.edu.uteq.sigemi.modelo.EstadoCaja;
import ec.edu.uteq.sigemi.modelo.NombreRol;
import ec.edu.uteq.sigemi.repositorio.CajaRepository;
import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Optional;
import java.util.stream.Stream;
import org.junit.jupiter.api.AfterEach;
import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.extension.ExtendWith;
import org.junit.jupiter.api.io.TempDir;
import org.mockito.InOrder;
import org.mockito.Mock;
import org.mockito.junit.jupiter.MockitoExtension;
import org.springframework.security.authentication.UsernamePasswordAuthenticationToken;
import org.springframework.security.core.context.SecurityContextHolder;
import org.springframework.security.core.session.SessionRegistry;
import org.springframework.security.core.session.SessionRegistryImpl;

@ExtendWith(MockitoExtension.class)
class RespaldoServiceTest {

    private static final String ANTIGUO = "sigemi_20200101-080000-000.dump";

    @Mock
    private HerramientasPostgres postgres;

    @Mock
    private ModoMantenimiento mantenimiento;

    @Mock
    private CajaRepository cajaRepository;

    @TempDir
    private Path carpetaTemporal;

    private final SessionRegistry sessionRegistry = new SessionRegistryImpl();
    private Path carpeta;
    private Path usb;
    private RespaldoService respaldoService;

    @BeforeEach
    void preparar() {
        carpeta = carpetaTemporal.resolve("respaldos");
        usb = carpetaTemporal.resolve("usb");
        when(postgres.nombreDeLaBase()).thenReturn("sigemi");
        lenient().doAnswer(llamada -> Files.writeString(llamada.getArgument(0), "copia"))
                .when(postgres).respaldar(any());
        lenient().when(postgres.esRespaldoValido(any())).thenReturn(true);
        respaldoService = crearServicio(usb.toString());
        UsuarioAutenticado administrador = usuario(1);
        sessionRegistry.registerNewSession("sesion-admin", administrador);
        SecurityContextHolder.getContext().setAuthentication(
                UsernamePasswordAuthenticationToken.authenticated(administrador, null, List.of()));
    }

    @AfterEach
    void limpiar() {
        SecurityContextHolder.clearContext();
    }

    @Test
    void generarRespaldo_conMemoriaUsb_dejaLasDosCopias() {
        RespaldoDTO respaldo = respaldoService.generarRespaldo();

        assertTrue(respaldo.isCopiaEnUsb());
        assertEquals(5, respaldo.getTamanoBytes());
        assertTrue(Files.exists(carpeta.resolve(respaldo.getNombreArchivo())));
        assertTrue(Files.exists(usb.resolve(respaldo.getNombreArchivo())));
    }

    @Test
    void generarRespaldo_memoriaDesconectada_valeYAvisa() throws IOException {
        // Un archivo en lugar de la carpeta impide crearla, como una memoria que no está.
        Files.writeString(usb, "");

        RespaldoDTO respaldo = respaldoService.generarRespaldo();

        assertFalse(respaldo.isCopiaEnUsb());
        assertTrue(Files.exists(carpeta.resolve(respaldo.getNombreArchivo())));
    }

    @Test
    void generarRespaldo_fallaPgDump_noDejaUnArchivoIncompleto() throws IOException {
        doAnswer(llamada -> {
            Files.writeString(llamada.getArgument(0), "a medias");
            throw new OperacionFallidaException("falló");
        }).when(postgres).respaldar(any());

        assertThrows(OperacionFallidaException.class, () -> respaldoService.generarRespaldo());
        assertTrue(archivosDe(carpeta).isEmpty());
    }

    @Test
    void generarRespaldo_masDeTreinta_borraSoloLosRespaldosMasAntiguos() throws IOException {
        Files.createDirectories(carpeta);
        for (int dia = 1; dia <= 30; dia++) {
            Files.writeString(carpeta.resolve("sigemi_202001%02d-080000-000.dump".formatted(dia)), "copia");
        }
        Files.writeString(carpeta.resolve("notas.txt"), "ajeno");
        Files.writeString(carpeta.resolve("otra_base_20190101-080000-000.dump"), "ajeno");

        respaldoService.generarRespaldo();

        List<String> archivos = archivosDe(carpeta);
        assertEquals(30, respaldoService.listarRespaldos().size());
        assertFalse(archivos.contains(ANTIGUO));
        assertTrue(archivos.containsAll(List.of("notas.txt", "otra_base_20190101-080000-000.dump")));
    }

    @Test
    void alCerrarCaja_fallaElRespaldo_noInterrumpeElCierre() {
        doThrow(new OperacionFallidaException("falló")).when(postgres).respaldar(any());

        assertDoesNotThrow(() -> respaldoService.alCerrarCaja(new CajaCerradaEvent(4, LocalDateTime.now())));
    }

    @Test
    void listarRespaldos_enCarpetaYSoloEnUsb_losUneDelMasRecienteAlMasAntiguo() throws IOException {
        crearRespaldo(usb, ANTIGUO);
        String reciente = respaldoService.generarRespaldo().getNombreArchivo();

        assertEquals(List.of(reciente, ANTIGUO),
                respaldoService.listarRespaldos().stream().map(RespaldoDTO::getNombreArchivo).toList());
    }

    @Test
    void listarRespaldos_sinCarpetas_devuelveUnaListaVacia() {
        assertTrue(crearServicio("").listarRespaldos().isEmpty());
    }

    @Test
    void restaurarRespaldo_todoBien_sigueElOrdenSeguroYCierraLasSesiones() throws IOException {
        crearRespaldo(carpeta, ANTIGUO);

        respaldoService.restaurarRespaldo(ANTIGUO);

        InOrder orden = inOrder(mantenimiento, postgres);
        orden.verify(mantenimiento).iniciar();
        orden.verify(postgres).respaldar(any());
        orden.verify(postgres).restaurarEnBaseTemporal(carpeta.resolve(ANTIGUO));
        orden.verify(postgres).desconectarAplicacion();
        orden.verify(postgres).cambiarDeBase();
        orden.verify(postgres).reconectarAplicacion();
        orden.verify(postgres).eliminarBasesTemporales();
        orden.verify(mantenimiento).terminar();
        assertTrue(sessionRegistry.getSessionInformation("sesion-admin").isExpired());
    }

    @Test
    void restaurarRespaldo_eligeElMasAntiguoDeTreinta_noLoBorraAntesDeUsarlo() throws IOException {
        for (int dia = 1; dia <= 30; dia++) {
            crearRespaldo(carpeta, "sigemi_202001%02d-080000-000.dump".formatted(dia));
        }

        respaldoService.restaurarRespaldo(ANTIGUO);

        assertTrue(Files.exists(carpeta.resolve(ANTIGUO)));
    }

    @Test
    void restaurarRespaldo_fallaLaRestauracion_noCambiaDeBaseYReabreElSistema() throws IOException {
        crearRespaldo(carpeta, ANTIGUO);
        doThrow(new OperacionFallidaException("falló")).when(postgres).restaurarEnBaseTemporal(any());

        assertThrows(OperacionFallidaException.class, () -> respaldoService.restaurarRespaldo(ANTIGUO));

        verify(postgres, never()).cambiarDeBase();
        verify(postgres).eliminarBasesTemporales();
        verify(mantenimiento).terminar();
        assertFalse(sessionRegistry.getSessionInformation("sesion-admin").isExpired());
    }

    @Test
    void restaurarRespaldo_fallaElCambioDeBase_vuelveAConectarLaAplicacion() throws IOException {
        crearRespaldo(carpeta, ANTIGUO);
        doThrow(new ReglaNegocioException("en uso")).when(postgres).cambiarDeBase();

        assertThrows(ReglaNegocioException.class, () -> respaldoService.restaurarRespaldo(ANTIGUO));

        verify(postgres).reconectarAplicacion();
        verify(mantenimiento).terminar();
    }

    @Test
    void restaurarRespaldo_nombreInventado_noSaleDeLaCarpeta() {
        for (String nombre : List.of("../sigemi_20200101-080000-000.dump", "C:/Windows/win.ini", ANTIGUO)) {
            assertThrows(RecursoNoEncontradoException.class, () -> respaldoService.restaurarRespaldo(nombre));
        }
        verify(mantenimiento, never()).iniciar();
    }

    @Test
    void verificarPrecondiciones_cajaAbierta_lanzaReglaNegocio() {
        when(cajaRepository.findByEstadoCaja(EstadoCaja.ABIERTA)).thenReturn(Optional.of(new Caja()));

        assertThrows(ReglaNegocioException.class, () -> respaldoService.verificarPrecondiciones(ANTIGUO));
    }

    @Test
    void verificarPrecondiciones_otroUsuarioConSesion_lanzaReglaNegocioHastaQueSale() throws IOException {
        crearRespaldo(carpeta, ANTIGUO);
        sessionRegistry.registerNewSession("sesion-cajero", usuario(2));
        assertThrows(ReglaNegocioException.class, () -> respaldoService.verificarPrecondiciones(ANTIGUO));

        sessionRegistry.removeSessionInformation("sesion-cajero");

        assertDoesNotThrow(() -> respaldoService.verificarPrecondiciones(ANTIGUO));
    }

    @Test
    void verificarPrecondiciones_archivoDanado_lanzaReglaNegocio() throws IOException {
        crearRespaldo(carpeta, ANTIGUO);
        when(postgres.esRespaldoValido(any())).thenReturn(false);

        assertThrows(ReglaNegocioException.class, () -> respaldoService.verificarPrecondiciones(ANTIGUO));
    }

    private RespaldoService crearServicio(String carpetaUsb) {
        return new RespaldoService(
                postgres, mantenimiento, cajaRepository, sessionRegistry, carpeta.toString(), carpetaUsb);
    }

    private static UsuarioAutenticado usuario(Integer idUsuario) {
        return new UsuarioAutenticado(idUsuario, "u" + idUsuario, "Usuario", "", NombreRol.ADMINISTRADOR, true);
    }

    private static void crearRespaldo(Path carpeta, String nombre) throws IOException {
        Files.createDirectories(carpeta);
        Files.writeString(carpeta.resolve(nombre), "copia");
    }

    private static List<String> archivosDe(Path carpeta) throws IOException {
        try (Stream<Path> archivos = Files.list(carpeta)) {
            return archivos.map(archivo -> archivo.getFileName().toString()).toList();
        }
    }
}
