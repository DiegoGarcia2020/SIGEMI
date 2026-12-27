package ec.edu.uteq.sigemi.modelo;

/** Motivos por los que cambia el stock fuera de ventas e ingresos. Mismos valores que el CHECK del A9. */
public enum TipoMovimiento {
    INVENTARIO_INICIAL,
    CONTEO_FISICO,
    BAJA,
    APERTURA_SALIDA,
    APERTURA_ENTRADA
}
