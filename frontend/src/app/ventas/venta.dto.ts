export type FormaPago = 'EFECTIVO' | 'TRANSFERENCIA';
export type EstadoVenta = 'CONFIRMADA' | 'ANULADA';

export interface LineaVentaRequest {
  idProducto: number;
  cantidad: number;
}

/** El precio no se envía: lo pone el servidor (RN-05). */
export interface VentaRequest {
  formaPago: FormaPago;
  montoRecibido: number | null;
  referenciaTransferencia: string | null;
  transferenciaConfirmada: boolean | null;
  lineas: LineaVentaRequest[];
}

export interface VentaDTO {
  idVenta: number;
  fechaVenta: string;
  totalVenta: number;
  formaPago: FormaPago;
  referenciaTransferencia: string | null;
  cambio: number | null;
  estadoVenta: EstadoVenta;
}

export interface LineaTicketDTO {
  nombreProducto: string;
  cantidad: number;
  precioUnitario: number;
  subtotal: number;
}

export interface TicketDTO {
  idVenta: number;
  fechaVenta: string;
  cajero: string;
  lineas: LineaTicketDTO[];
  totalVenta: number;
  /** Nulo si se pagó por transferencia. */
  montoRecibido: number | null;
  cambio: number | null;
  referenciaTransferencia: string | null;
}
