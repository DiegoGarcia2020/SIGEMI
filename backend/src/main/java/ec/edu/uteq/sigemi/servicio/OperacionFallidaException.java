package ec.edu.uteq.sigemi.servicio;

/** Falló algo ajeno a los datos, como pg_dump o el disco. La API responde 500 con este mensaje. */
public class OperacionFallidaException extends RuntimeException {

    public OperacionFallidaException(String mensaje) {
        super(mensaje);
    }

    public OperacionFallidaException(String mensaje, Throwable causa) {
        super(mensaje, causa);
    }
}
