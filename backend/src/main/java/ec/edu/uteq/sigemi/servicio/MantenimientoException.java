package ec.edu.uteq.sigemi.servicio;

/** El sistema está restaurando un respaldo y no atiende otras peticiones; la API responde 503. */
public class MantenimientoException extends RuntimeException {

    public MantenimientoException() {
        super("Se está restaurando un respaldo. Espere unos minutos");
    }
}
