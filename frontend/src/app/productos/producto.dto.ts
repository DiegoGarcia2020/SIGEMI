/** Producto para la caja. No trae el costo: el cajero no debe verlo. */
export interface ProductoDTO {
  idProducto: number;
  codigoBarras: string;
  nombreProducto: string;
  categoria: string;
  precioVenta: number;
  stock: number;
  stockBajo: boolean;
  /** Paquete del que sale este producto; nulo si no se vende suelto (RF-13). */
  idProductoPaquete: number | null;
  unidadesPorPaquete: number | null;
  stockPaquete: number | null;
}

/** Producto completo, con el costo. Solo para el administrador. */
export interface ProductoDetalleDTO {
  idProducto: number;
  codigoBarras: string;
  nombreProducto: string;
  idCategoria: number;
  categoria: string;
  costo: number;
  precioVenta: number;
  stock: number;
  stockMinimo: number;
  idProductoPaquete: number | null;
  unidadesPorPaquete: number | null;
  activo: boolean;
}

/** El stock no se envía: cambia con ingresos, ventas y movimientos. */
export interface ProductoRequest {
  codigoBarras: string;
  nombreProducto: string;
  idCategoria: number;
  costo: number;
  precioVenta: number;
  /** Si es nulo, el servidor guarda 5 (RF-06). */
  stockMinimo: number | null;
  idProductoPaquete: number | null;
  unidadesPorPaquete: number | null;
}

export interface CategoriaDTO {
  idCategoria: number | null;
  nombreCategoria: string;
  activo: boolean | null;
}
