namespace SIGEMI.Entidades;

// Los valores van en mayúsculas porque son los textos de los CHECK de la base (A13, E14)
public enum NombreRol { ADMINISTRADOR, CAJERO }

public enum EstadoIngreso { REGISTRADO, ANULADO }

public enum TipoMovimiento { INVENTARIO_INICIAL, CONTEO_FISICO, BAJA, APERTURA_SALIDA, APERTURA_ENTRADA }

public enum EstadoSolicitud { PENDIENTE, ATENDIDA }

public enum EstadoCaja { ABIERTA, CERRADA }

public enum FormaPago { EFECTIVO, TRANSFERENCIA }

public enum EstadoVenta { CONFIRMADA, ANULADA }
