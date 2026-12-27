package ec.edu.uteq.sigemi.servicio;

/** Una regla de negocio impide la operación; la API responde 409. */
public class ReglaNegocioException extends RuntimeException {

    public ReglaNegocioException(String mensaje) {
        super(mensaje);
    }
}
