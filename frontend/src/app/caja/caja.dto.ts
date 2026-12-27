export type EstadoCaja = 'ABIERTA' | 'CERRADA';

export interface CajaDTO {
  idCaja: number;
  fechaApertura: string;
  montoInicial: number;
  estadoCaja: EstadoCaja;
  /** Monto inicial más las ventas en efectivo: lo que debería haber en la caja. */
  efectivoAcumulado: number;
}

export interface CierreCajaDTO {
  idCaja: number;
  fechaApertura: string;
  fechaCierre: string;
  montoInicial: number;
  ventasEfectivo: number;
  ventasTransferencia: number;
  efectivoEsperado: number;
  efectivoContado: number;
  /** Negativa si falta dinero. */
  diferencia: number;
}
