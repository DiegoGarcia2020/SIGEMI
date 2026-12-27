package ec.edu.uteq.sigemi.config;

import ec.edu.uteq.sigemi.dto.ErrorDTO;
import ec.edu.uteq.sigemi.servicio.DatosNoValidosException;
import ec.edu.uteq.sigemi.servicio.MantenimientoException;
import ec.edu.uteq.sigemi.servicio.OperacionFallidaException;
import ec.edu.uteq.sigemi.servicio.RecursoNoEncontradoException;
import ec.edu.uteq.sigemi.servicio.ReglaNegocioException;
import java.util.Map;
import lombok.extern.slf4j.Slf4j;
import org.springframework.dao.DataAccessException;
import org.springframework.http.HttpHeaders;
import org.springframework.http.HttpStatus;
import org.springframework.http.HttpStatusCode;
import org.springframework.http.MediaType;
import org.springframework.http.ResponseEntity;
import org.springframework.security.access.AccessDeniedException;
import org.springframework.security.authentication.BadCredentialsException;
import org.springframework.security.authentication.InternalAuthenticationServiceException;
import org.springframework.security.core.AuthenticationException;
import org.springframework.validation.BindException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;
import org.springframework.web.context.request.WebRequest;
import org.springframework.web.servlet.mvc.method.annotation.ResponseEntityExceptionHandler;

/** Convierte todos los errores de la API en un JSON con un mensaje para la pantalla (A13, E35 y E36). */
@Slf4j
@RestControllerAdvice
public class ManejadorErrores extends ResponseEntityExceptionHandler {

    /** Texto que aparece en el error de la base (restricción o disparador del A9) y mensaje para la pantalla. */
    private static final Map<String, String> MENSAJES_DE_LA_BASE = Map.ofEntries(
            Map.entry("ak_nombre_usuario", "Ya existe un usuario con ese nombre de usuario"),
            Map.entry("ultimo administrador activo", "Debe quedar al menos un administrador activo"),
            Map.entry("ak_nombre_categoria", "Ya existe una categoría con ese nombre"),
            Map.entry("ak_codigo_barras", "Ya existe un producto con ese código"),
            Map.entry("no puede ser el paquete de otro", "El paquete elegido es un producto suelto"),
            Map.entry("no puede ser suelto", "Este producto ya es el paquete de otros; no puede ser suelto"),
            Map.entry("ak_factura_proveedor", "Esa factura del proveedor ya está registrada"),
            Map.entry("esta anulado y no se puede modificar", "El ingreso ya está anulado"),
            Map.entry("ck_producto_stock", "No hay stock suficiente"),
            Map.entry("ux_caja_una_abierta", "Ya hay una caja abierta"),
            Map.entry("ya esta cerrada y no se puede modificar", "La caja ya está cerrada"),
            Map.entry("no esta abierta (RN-08)", "Abra la caja para vender"),
            Map.entry("es anterior a la apertura de la caja", "Revise la hora de la computadora: está atrasada"),
            Map.entry("ya esta anulada y no se puede modificar", "La venta ya está anulada"),
            Map.entry("es de una caja cerrada", "Solo se anulan ventas de la caja abierta"),
            Map.entry("Solo un administrador activo puede anular", "Solo un administrador puede anular ventas"));

    @ExceptionHandler(BadCredentialsException.class)
    public ResponseEntity<Object> credencialesIncorrectas(BadCredentialsException error) {
        // No se dice cuál de los dos datos falló (RF-01).
        return responder(HttpStatus.UNAUTHORIZED, "Usuario o contraseña incorrectos");
    }

    @ExceptionHandler(AuthenticationException.class)
    public ResponseEntity<Object> sinSesion(AuthenticationException error) {
        return responder(HttpStatus.UNAUTHORIZED, "Inicie sesión para continuar");
    }

    @ExceptionHandler(AccessDeniedException.class)
    public ResponseEntity<Object> sinPermiso(AccessDeniedException error) {
        return responder(HttpStatus.FORBIDDEN, "No tiene permiso para realizar esta acción");
    }

    @ExceptionHandler(RecursoNoEncontradoException.class)
    public ResponseEntity<Object> noEncontrado(RecursoNoEncontradoException error) {
        return responder(HttpStatus.NOT_FOUND, error.getMessage());
    }

    @ExceptionHandler(DatosNoValidosException.class)
    public ResponseEntity<Object> datosNoValidos(DatosNoValidosException error) {
        return responder(HttpStatus.BAD_REQUEST, error.getMessage());
    }

    @ExceptionHandler(ReglaNegocioException.class)
    public ResponseEntity<Object> reglaIncumplida(ReglaNegocioException error) {
        return responder(HttpStatus.CONFLICT, error.getMessage());
    }

    @ExceptionHandler(MantenimientoException.class)
    public ResponseEntity<Object> enMantenimiento(MantenimientoException error) {
        return responder(HttpStatus.SERVICE_UNAVAILABLE, error.getMessage());
    }

    @ExceptionHandler(OperacionFallidaException.class)
    public ResponseEntity<Object> operacionFallida(OperacionFallidaException error) {
        log.error("Falló una operación", error);
        return responder(HttpStatus.INTERNAL_SERVER_ERROR, error.getMessage());
    }

    /** Reglas que rechazó la base, por ejemplo cuando dos operaciones coinciden. */
    @ExceptionHandler(DataAccessException.class)
    public ResponseEntity<Object> rechazoDeLaBase(DataAccessException error) {
        String detalle = String.valueOf(error.getMostSpecificCause().getMessage());
        return MENSAJES_DE_LA_BASE.entrySet().stream()
                .filter(regla -> detalle.contains(regla.getKey()))
                .findFirst()
                .map(regla -> responder(HttpStatus.CONFLICT, regla.getValue()))
                .orElseGet(() -> errorInesperado(error));
    }

    /** Incluye los fallos internos del inicio de sesión, como una base de datos detenida. */
    @ExceptionHandler({Exception.class, InternalAuthenticationServiceException.class})
    public ResponseEntity<Object> errorInesperado(Exception error) {
        log.error("Error inesperado en la API", error);
        return responder(HttpStatus.INTERNAL_SERVER_ERROR, "Ocurrió un error. Inténtelo de nuevo");
    }

    /** Errores que detecta Spring antes de llegar al servicio: datos no válidos, ruta inexistente, etc. */
    @Override
    protected ResponseEntity<Object> handleExceptionInternal(
            Exception error, Object cuerpo, HttpHeaders encabezados, HttpStatusCode estado, WebRequest peticion) {
        String mensaje = "Los datos enviados no son válidos";
        if (error instanceof BindException validacion && validacion.getFieldError() != null) {
            mensaje = validacion.getFieldError().getDefaultMessage();
        } else if (estado.isSameCodeAs(HttpStatus.NOT_FOUND)) {
            mensaje = "La dirección solicitada no existe";
        } else if (estado.isSameCodeAs(HttpStatus.METHOD_NOT_ALLOWED)) {
            mensaje = "La operación no está permitida en esta dirección";
        } else if (estado.is5xxServerError()) {
            return errorInesperado(error);
        }
        return responder(estado, mensaje);
    }

    private static ResponseEntity<Object> responder(HttpStatusCode estado, String mensaje) {
        return ResponseEntity.status(estado).contentType(MediaType.APPLICATION_JSON).body(new ErrorDTO(mensaje));
    }
}
