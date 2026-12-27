package ec.edu.uteq.sigemi.servicio;

import com.zaxxer.hikari.HikariDataSource;
import com.zaxxer.hikari.HikariPoolMXBean;
import java.io.IOException;
import java.net.URI;
import java.nio.charset.Charset;
import java.nio.file.Files;
import java.nio.file.Path;
import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.sql.Statement;
import java.time.Duration;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.TimeUnit;
import java.util.regex.Pattern;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

/**
 * Programas y órdenes de PostgreSQL para respaldar y restaurar. Usa el rol sigemi_admin, dueño de la base;
 * el de la API no puede hacerlo (A12, sección 2.3).
 */
@Slf4j
@Component
public class HerramientasPostgres {

    private static final String ROL_ADMINISTRADOR = "sigemi_admin";
    private static final String BASE_DE_SERVICIO = "postgres";
    private static final Pattern NOMBRE_DE_BASE = Pattern.compile("[a-z][a-z0-9_]{0,40}");
    private static final Duration TIEMPO_MAXIMO = Duration.ofMinutes(15);
    private static final Duration ESPERA_DEL_POOL = Duration.ofSeconds(15);
    private static final long PAUSA_MILISEGUNDOS = 50;
    /** Con la que escriben sus mensajes los programas de Windows. */
    private static final Charset CODIFICACION_DE_WINDOWS = Charset.forName(System.getProperty("native.encoding"));
    private static final String BASE_EN_USO = "55006";
    private static final int TABLAS = 12;
    private static final int DISPARADORES = 21;

    private final HikariDataSource dataSource;
    private final String rutaPgDump;
    private final String rutaPgRestore;
    private final String contrasena;
    private final String servidor;
    private final int puerto;
    private final String base;

    public HerramientasPostgres(
            HikariDataSource dataSource,
            @Value("${spring.datasource.url}") String url,
            @Value("${sigemi.postgres.pg-dump}") String rutaPgDump,
            @Value("${sigemi.postgres.pg-restore}") String rutaPgRestore,
            @Value("${sigemi.postgres.contrasena-administrador}") String contrasena) {
        URI direccion = URI.create(url.substring("jdbc:".length()));
        this.dataSource = dataSource;
        this.rutaPgDump = rutaPgDump;
        this.rutaPgRestore = rutaPgRestore;
        this.contrasena = contrasena;
        this.servidor = direccion.getHost();
        this.puerto = direccion.getPort() == -1 ? 5432 : direccion.getPort();
        this.base = direccion.getPath().substring(1);
        if (!NOMBRE_DE_BASE.matcher(base).matches()) {
            throw new IllegalArgumentException("Nombre de base no admitido: " + base);
        }
    }

    public String nombreDeLaBase() {
        return base;
    }

    /** Copia la base completa en un archivo. */
    public void respaldar(Path destino) {
        ejecutar("No se pudo generar el respaldo", rutaPgDump, "-Fc", "-d", base, "-f", destino.toString());
    }

    /** Indica si el archivo es un respaldo que pg_restore puede leer. */
    public boolean esRespaldoValido(Path archivo) {
        try {
            ejecutar("No se pudo leer el respaldo", rutaPgRestore, "--list", archivo.toString());
            return true;
        } catch (OperacionFallidaException error) {
            return false;
        }
    }

    /** Restaura el archivo en una base temporal y la revisa. La base principal no se toca. */
    public void restaurarEnBaseTemporal(Path archivo) {
        eliminarBasesTemporales();
        // El mismo idioma con que el A12 crea la base.
        ejecutarSql(BASE_DE_SERVICIO, "No se pudo crear la base temporal",
                "CREATE DATABASE " + temporal() + " OWNER " + ROL_ADMINISTRADOR
                        + " TEMPLATE template0 ENCODING 'UTF8' LOCALE_PROVIDER icu ICU_LOCALE 'es-EC'");
        ejecutar("No se pudo restaurar el respaldo; los datos actuales no cambiaron", rutaPgRestore,
                "--single-transaction", "--exit-on-error", "-d", temporal(), archivo.toString());
        // pg_dump no guarda estos ajustes de la base (A12, sección 2.8).
        ejecutarSql(BASE_DE_SERVICIO, "No se pudieron aplicar los permisos",
                "REVOKE ALL ON DATABASE " + temporal() + " FROM PUBLIC",
                "GRANT CONNECT ON DATABASE " + temporal() + " TO sigemi_app",
                "ALTER DATABASE " + temporal() + " SET timezone TO 'America/Guayaquil'");
        exigirBaseCompleta();
    }

    /** La base temporal toma el nombre de la principal. O cambian los dos nombres o no cambia ninguno. */
    public void cambiarDeBase() {
        try (Connection conexion = conectar(BASE_DE_SERVICIO); Statement orden = conexion.createStatement()) {
            conexion.setAutoCommit(false);
            orden.execute("ALTER DATABASE " + base + " RENAME TO " + anterior());
            orden.execute("ALTER DATABASE " + temporal() + " RENAME TO " + base);
            conexion.commit();
        } catch (SQLException error) {
            if (BASE_EN_USO.equals(error.getSQLState())) {
                throw new ReglaNegocioException(
                        "Otro programa está usando la base de datos; ciérrelo e inténtelo de nuevo");
            }
            throw new OperacionFallidaException("No se pudo cambiar de base; los datos actuales no cambiaron", error);
        }
    }

    /** Elimina la base temporal y la reemplazada, si existen. */
    public void eliminarBasesTemporales() {
        ejecutarSql(BASE_DE_SERVICIO, "No se pudieron eliminar las bases temporales",
                "DROP DATABASE IF EXISTS " + temporal(),
                "DROP DATABASE IF EXISTS " + anterior());
    }

    /** Cierra las conexiones de la API para poder cambiar el nombre de la base. */
    public void desconectarAplicacion() {
        HikariPoolMXBean pool = dataSource.getHikariPoolMXBean();
        pool.suspendPool();
        long limite = System.nanoTime() + ESPERA_DEL_POOL.toNanos();
        do {
            pool.softEvictConnections();
            if (pool.getTotalConnections() == 0) {
                return;
            }
            pausar();
        } while (System.nanoTime() < limite);
        throw new OperacionFallidaException("No se pudieron cerrar las conexiones; los datos actuales no cambiaron");
    }

    public void reconectarAplicacion() {
        dataSource.getHikariPoolMXBean().resumePool();
    }

    private String temporal() {
        return base + "_restauracion";
    }

    private String anterior() {
        return base + "_anterior";
    }

    private void exigirBaseCompleta() {
        String consulta = """
                SELECT (SELECT COUNT(*) FROM pg_tables WHERE schemaname = 'public') = %d
                   AND (SELECT COUNT(*) FROM pg_trigger WHERE NOT tgisinternal) = %d
                   AND has_table_privilege('sigemi_app', 'public.venta', 'INSERT')
                """.formatted(TABLAS, DISPARADORES);
        try (Connection conexion = conectar(temporal());
                Statement orden = conexion.createStatement();
                ResultSet resultado = orden.executeQuery(consulta)) {
            if (resultado.next() && resultado.getBoolean(1)) {
                return;
            }
        } catch (SQLException error) {
            log.warn("No se pudo revisar la base restaurada", error);
        }
        throw new ReglaNegocioException("El archivo no es un respaldo completo de SIGEMI");
    }

    private void ejecutarSql(String baseDestino, String mensajeDeError, String... ordenes) {
        try (Connection conexion = conectar(baseDestino); Statement orden = conexion.createStatement()) {
            for (String sql : ordenes) {
                orden.execute(sql);
            }
        } catch (SQLException error) {
            throw new OperacionFallidaException(mensajeDeError, error);
        }
    }

    private Connection conectar(String baseDestino) throws SQLException {
        return DriverManager.getConnection(
                "jdbc:postgresql://%s:%d/%s".formatted(servidor, puerto, baseDestino), ROL_ADMINISTRADOR, contrasena);
    }

    /** Ejecuta pg_dump o pg_restore. La contraseña va en el entorno para que no se vea en la orden. */
    private void ejecutar(String mensajeDeError, String programa, String... argumentos) {
        List<String> orden = new ArrayList<>(List.of(
                programa, "-h", servidor, "-p", String.valueOf(puerto), "-U", ROL_ADMINISTRADOR, "--no-password"));
        orden.addAll(List.of(argumentos));
        Path salida = null;
        try {
            salida = Files.createTempFile("sigemi", ".log");
            ProcessBuilder constructor = new ProcessBuilder(orden)
                    .redirectErrorStream(true)
                    .redirectOutput(salida.toFile());
            constructor.environment().put("PGPASSWORD", contrasena);
            Process proceso = constructor.start();
            if (!proceso.waitFor(TIEMPO_MAXIMO.toSeconds(), TimeUnit.SECONDS)) {
                proceso.destroyForcibly();
                throw new OperacionFallidaException(mensajeDeError + ": tardó demasiado");
            }
            if (proceso.exitValue() != 0) {
                log.error("{}. Salida del programa: {}", mensajeDeError,
                        new String(Files.readAllBytes(salida), CODIFICACION_DE_WINDOWS));
                throw new OperacionFallidaException(mensajeDeError);
            }
        } catch (IOException error) {
            throw new OperacionFallidaException(mensajeDeError, error);
        } catch (InterruptedException interrupcion) {
            Thread.currentThread().interrupt();
            throw new OperacionFallidaException(mensajeDeError, interrupcion);
        } finally {
            borrarSinFallar(salida);
        }
    }

    private static void borrarSinFallar(Path archivo) {
        try {
            if (archivo != null) {
                Files.deleteIfExists(archivo);
            }
        } catch (IOException error) {
            log.warn("No se pudo borrar {}", archivo, error);
        }
    }

    private static void pausar() {
        try {
            Thread.sleep(PAUSA_MILISEGUNDOS);
        } catch (InterruptedException interrupcion) {
            Thread.currentThread().interrupt();
            throw new OperacionFallidaException("Se interrumpió la restauración", interrupcion);
        }
    }
}
