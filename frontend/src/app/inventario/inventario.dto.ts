export type EstadoIngreso = 'REGISTRADO' | 'ANULADO';
export type TipoMovimiento = 'INVENTARIO_INICIAL' | 'CONTEO_FISICO' | 'BAJA' | 'APERTURA_SALIDA' | 'APERTURA_ENTRADA';

/** Solo el nombre es obligatorio (RF-09). */
export interface ProveedorDTO {
  idProveedor: number | null;
  nombreProveedor: string;
  telefono: string | null;
  ruc: string | null;
  activo: boolean | null;
}

export interface LineaIngresoRequest {
  idProducto: number;
  cantidad: number;
  costoUnitario: number;
}

export interface IngresoRequest {
  idProveedor: number;
  numeroFactura: string;
  fechaFactura: string;
  totalIngreso: number;
  lineas: LineaIngresoRequest[];
}

export interface IngresoDTO {
  idIngreso: number;
  proveedor: string;
  numeroFactura: string;
  fechaRegistro: string;
  totalIngreso: number;
  estadoIngreso: EstadoIngreso;
}

/** La cantidad siempre va en positivo. */
export interface MovimientoRequest {
  idProducto: number;
  tipoMovimiento: TipoMovimiento;
  cantidad: number;
  motivo: string;
}

export interface AperturaPaqueteRequest {
  idProductoSuelto: number;
  paquetes: number;
}

export interface MovimientoDTO {
  idMovimiento: number;
  producto: string;
  tipoMovimiento: TipoMovimiento;
  cantidad: number;
  stockResultante: number;
}

export interface SolicitudRequest {
  descripcionProducto: string;
  idProducto: number | null;
}

export interface SolicitudDTO {
  idSolicitud: number;
  descripcionProducto: string;
  numeroSolicitudes: number;
  fechaUltimaSolicitud: string;
}

export interface StockBajoDTO {
  idProducto: number;
  nombreProducto: string;
  categoria: string;
  stock: number;
  stockMinimo: number;
}
