package ec.edu.uteq.sigemi.servicio;

import ec.edu.uteq.sigemi.dto.RespaldoDTO;
import ec.edu.uteq.sigemi.modelo.EstadoCaja;
import ec.edu.uteq.sigemi.repositorio.CajaRepository;
import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.StandardCopyOption;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.Comparator;
import java.util.List;
import java.util.Optional;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import java.util.stream.Stream;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.security.core.context.SecurityContextHolder;
import org.springframework.security.core.session.SessionInformation;
import org.springframework.security.core.session.SessionRegistry;
import org.springframework.stereotype.Service;
import org.springframework.transaction.event.TransactionPhase;
import org.springframework.transaction.event.TransactionalEventListener;

/** Respaldo y restauración de la base de datos (AR-6, AR-7 y VC-8). */
@Slf4j
@Service
public class RespaldoService {

    private static final int MAXIMO_RESPALDOS = 30;
    private static final DateTimeFormatter FECHA_DEL_NOMBRE = DateTimeFormatter.ofPattern("yyyyMMdd-HHmmss-SSS");

    private final HerramientasPostgres postgres;
    private final ModoMantenimiento mantenimiento;
    private final CajaRepository cajaRepository;
    private final SessionRegistry sessionRegistry;
    private final Path carpetaRespaldos;
    private final Optional<Path> carpetaUsb;
    private final Pattern nombreValido;

    public RespaldoService(
            HerramientasPostgres postgres,
            ModoMantenimiento mantenimiento,
            CajaRepository cajaRepository,
            SessionRegistry sessionRegistry,
            @Value("${sigemi.respaldos.carpeta}") String carpetaRespaldos,
            @Value("${sigemi.respaldos.carpeta-usb}") String carpetaUsb) {
        this.postgres = postgres;
        this.mantenimiento = mantenimiento;
        this.cajaRepository = cajaRepository;
        this.sessionRegistry = sessionRegistry;
        this.carpetaRespaldos = Path.of(carpetaRespaldos);
        this.carpetaUsb = carpetaUsb.isBlank() ? Optional.empty() : Optional.of(Path.of(carpetaUsb));
        this.nombreValido = Pattern.compile(
                Pattern.quote(postgres.nombreDeLaBase()) + "_(\\d{8}-\\d{6}-\\d{3})\\.dump");
    }

    /** Genera un respaldo, lo copia a la memoria USB y conserva los 30 más recientes (RF-28). */
    public synchronized RespaldoDTO generarRespaldo() {
        RespaldoDTO respaldo = guardarRespaldo();
        borrarAntiguos(carpetaRespaldos);
        carpetaUsb.ifPresent(this::borrarAntiguos);
        return respaldo;
    }

    /** Respalda cuando el cierre ya está guardado. Si falla, el cierre se conserva (RF-28; A11, 11.5). */
    @TransactionalEventListener(phase = TransactionPhase.AFTER_COMMIT)
    public void alCerrarCaja(CajaCerradaEvent evento) {
        try {
            generarRespaldo();
        } catch (RuntimeException error) {
            log.error("Falló el respaldo automático del cierre de la caja {}", evento.idCaja(), error);
        }
    }

    /** Respaldos de la carpeta y de la memoria USB, del más reciente al más antiguo. */
    public List<RespaldoDTO> listarRespaldos() {
        return Stream.concat(
                        archivosDe(carpetaRespaldos).stream(),
                        carpetaUsb.map(this::archivosDe).orElse(List.of()).stream())
                .map(archivo -> archivo.getFileName().toString())
                .distinct()
                .sorted(Comparator.reverseOrder())
                .map(this::describir)
                .toList();
    }

    /** Exige que no haya caja abierta ni otros usuarios, y que el archivo sea un respaldo (RF-29; A5, E-5). */
    public void verificarPrecondiciones(String nombreArchivo) {
        if (cajaRepository.findByEstadoCaja(EstadoCaja.ABIERTA).isPresent()) {
            throw new ReglaNegocioException("Cierre la caja antes de restaurar un respaldo");
        }
        if (hayOtrosUsuarios()) {
            throw new ReglaNegocioException("Otro usuario tiene la sesión abierta; pídale que la cierre");
        }
        if (!postgres.esRespaldoValido(buscarArchivo(nombreArchivo))) {
            throw new ReglaNegocioException("El archivo está dañado o no es un respaldo");
        }
    }

    /**
     * Reemplaza todos los datos por los de un respaldo (RF-29; A5, E-5).
     *
     * <p>Primero restaura en una base temporal: si algo falla, la base actual queda como estaba.
     */
    public void restaurarRespaldo(String nombreArchivo) {
        Path archivo = buscarArchivo(nombreArchivo);
        // Desde aquí nadie más puede guardar datos que la copia del estado actual no incluiría.
        mantenimiento.iniciar();
        try {
            verificarPrecondiciones(nombreArchivo);
            // No se borran respaldos antiguos: el elegido podría ser justo el más antiguo.
            guardarRespaldo();
            postgres.restaurarEnBaseTemporal(archivo);
            cambiarDeBase();
            log.warn("Se restauró el respaldo {}", nombreArchivo);
            cerrarTodasLasSesiones();
        } finally {
            eliminarBasesTemporales();
            mantenimiento.terminar();
        }
    }

    private void cambiarDeBase() {
        try {
            postgres.desconectarAplicacion();
            postgres.cambiarDeBase();
        } finally {
            postgres.reconectarAplicacion();
        }
    }

    private void eliminarBasesTemporales() {
        try {
            postgres.eliminarBasesTemporales();
        } catch (OperacionFallidaException error) {
            // No afecta a los datos: se vuelve a intentar en la siguiente restauración.
            log.warn("Quedó una base temporal sin eliminar", error);
        }
    }

    private RespaldoDTO guardarRespaldo() {
        String nombre = "%s_%s.dump".formatted(
                postgres.nombreDeLaBase(), LocalDateTime.now().format(FECHA_DEL_NOMBRE));
        Path destino = carpetaRespaldos.resolve(nombre);
        // Recibe su nombre definitivo al terminar: un respaldo interrumpido nunca aparece en la lista.
        Path parcial = carpetaRespaldos.resolve(nombre + ".parcial");
        try {
            Files.createDirectories(carpetaRespaldos);
            postgres.respaldar(parcial);
            Files.move(parcial, destino, StandardCopyOption.ATOMIC_MOVE);
        } catch (IOException error) {
            throw new OperacionFallidaException("No se pudo guardar el respaldo en " + carpetaRespaldos, error);
        } finally {
            borrarSinFallar(parcial);
        }
        carpetaUsb.ifPresent(usb -> copiarEnUsb(destino, usb));
        return describir(nombre);
    }

    /** Si la memoria no está conectada, el respaldo vale igual y RespaldoDTO avisa que falta la copia. */
    private void copiarEnUsb(Path respaldo, Path usb) {
        Path parcial = usb.resolve(respaldo.getFileName() + ".parcial");
        try {
            Files.createDirectories(usb);
            Files.copy(respaldo, parcial, StandardCopyOption.REPLACE_EXISTING);
            Files.move(parcial, usb.resolve(respaldo.getFileName()), StandardCopyOption.ATOMIC_MOVE);
        } catch (IOException error) {
            log.warn("No se pudo copiar el respaldo en la memoria USB ({})", usb, error);
            borrarSinFallar(parcial);
        }
    }

    private void borrarAntiguos(Path carpeta) {
        archivosDe(carpeta).stream()
                .sorted(Comparator.comparing((Path archivo) -> archivo.getFileName().toString()).reversed())
                .skip(MAXIMO_RESPALDOS)
                .forEach(RespaldoService::borrarSinFallar);
    }

    private List<Path> archivosDe(Path carpeta) {
        if (!Files.isDirectory(carpeta)) {
            return List.of();
        }
        try (Stream<Path> archivos = Files.list(carpeta)) {
            return archivos
                    .filter(archivo -> nombreValido.matcher(archivo.getFileName().toString()).matches())
                    .toList();
        } catch (IOException error) {
            throw new OperacionFallidaException("No se pudo leer la carpeta " + carpeta, error);
        }
    }

    private RespaldoDTO describir(String nombre) {
        Matcher partes = nombreValido.matcher(nombre);
        if (!partes.matches()) {
            throw new IllegalArgumentException("Nombre de respaldo no válido: " + nombre);
        }
        try {
            return new RespaldoDTO(
                    nombre,
                    LocalDateTime.parse(partes.group(1), FECHA_DEL_NOMBRE),
                    Files.size(buscarArchivo(nombre)),
                    carpetaUsb.filter(usb -> Files.exists(usb.resolve(nombre))).isPresent());
        } catch (IOException error) {
            throw new OperacionFallidaException("No se pudo leer el respaldo " + nombre, error);
        }
    }

    /** Solo acepta nombres generados por el sistema, así que no se puede salir de las carpetas. */
    private Path buscarArchivo(String nombreArchivo) {
        if (!nombreValido.matcher(nombreArchivo).matches()) {
            throw new RecursoNoEncontradoException("El respaldo no existe");
        }
        return Stream.concat(Stream.of(carpetaRespaldos), carpetaUsb.stream())
                .map(carpeta -> carpeta.resolve(nombreArchivo))
                .filter(Files::isRegularFile)
                .findFirst()
                .orElseThrow(() -> new RecursoNoEncontradoException("El respaldo no existe"));
    }

    private boolean hayOtrosUsuarios() {
        Object actual = SecurityContextHolder.getContext().getAuthentication().getPrincipal();
        Integer idActual = ((UsuarioAutenticado) actual).idUsuario();
        return sessionRegistry.getAllPrincipals().stream()
                .filter(principal -> !sessionRegistry.getAllSessions(principal, false).isEmpty())
                .anyMatch(principal -> !((UsuarioAutenticado) principal).idUsuario().equals(idActual));
    }

    /** Los usuarios y sus permisos pueden ser otros en los datos restaurados. */
    private void cerrarTodasLasSesiones() {
        sessionRegistry.getAllPrincipals().stream()
                .flatMap(principal -> sessionRegistry.getAllSessions(principal, false).stream())
                .forEach(SessionInformation::expireNow);
    }

    private static void borrarSinFallar(Path archivo) {
        try {
            Files.deleteIfExists(archivo);
        } catch (IOException error) {
            log.warn("No se pudo borrar {}", archivo, error);
        }
    }
}
