package ec.edu.uteq.sigemi.servicio;

/** El registro pedido no existe; la API responde 404. */
public class RecursoNoEncontradoException extends RuntimeException {

    public RecursoNoEncontradoException(String mensaje) {
        super(mensaje);
    }
}
