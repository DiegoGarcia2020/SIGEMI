export interface PanelDTO {
  numeroVentas: number;
  totalVendido: number;
  totalEfectivo: number;
  totalTransferencia: number;
  ganancia: number;
  productosVendidos: number;
  productosStockBajo: number;
  solicitudesPendientes: number;
}

/** Lo que se puede pedir en PDF; cada uno coincide con su dirección en la API. */
export type TipoReporte = 'ventas' | 'mas-vendidos' | 'inventario' | 'bajas';

export interface LineaInventarioDTO {
  codigoBarras: string;
  nombreProducto: string;
  categoria: string;
  stock: number;
  stockMinimo: number;
  costo: number;
  valorInventario: number;
  stockBajo: boolean;
}

export interface ReporteInventarioDTO {
  fechaCorte: string;
  valorTotal: number;
  productosStockBajo: number;
  bajasDelMes: number;
  lineas: LineaInventarioDTO[];
}

export interface RespaldoDTO {
  nombreArchivo: string;
  fecha: string;
  tamanoBytes: number;
  copiaEnUsb: boolean;
}
