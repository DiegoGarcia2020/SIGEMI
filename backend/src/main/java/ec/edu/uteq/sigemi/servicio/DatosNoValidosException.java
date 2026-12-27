package ec.edu.uteq.sigemi.servicio;

/** Los datos recibidos no tienen sentido juntos, por ejemplo un período al revés; la API responde 400. */
public class DatosNoValidosException extends RuntimeException {

    public DatosNoValidosException(String mensaje) {
        super(mensaje);
    }
}
