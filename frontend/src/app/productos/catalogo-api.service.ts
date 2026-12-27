import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CategoriaDTO, ProductoDTO, ProductoDetalleDTO, ProductoRequest } from './producto.dto';

@Injectable({ providedIn: 'root' })
export class CatalogoApiService {
  private readonly http = inject(HttpClient);

  /** Responde 404 si no hay un producto activo con ese código. */
  buscarPorCodigo(codigo: string): Observable<ProductoDTO> {
    return this.http.get<ProductoDTO>(`/api/productos/codigo/${encodeURIComponent(codigo)}`);
  }

  /** Busca hasta 20 productos activos por el nombre o el código (RF-07). */
  buscarPorNombre(texto: string): Observable<ProductoDTO[]> {
    return this.http.get<ProductoDTO[]>('/api/productos', { params: { texto } });
  }

  /** Todos los productos con su costo, también los desactivados. Solo para el administrador. */
  listarProductos(): Observable<ProductoDetalleDTO[]> {
    return this.http.get<ProductoDetalleDTO[]>('/api/productos');
  }

  obtenerProducto(id: number): Observable<ProductoDetalleDTO> {
    return this.http.get<ProductoDetalleDTO>(`/api/productos/${id}`);
  }

  /** Crea el producto si el id es nulo; si no, lo actualiza (RF-06). */
  guardarProducto(id: number | null, datos: ProductoRequest): Observable<ProductoDetalleDTO> {
    return id === null
      ? this.http.post<ProductoDetalleDTO>('/api/productos', datos)
      : this.http.put<ProductoDetalleDTO>(`/api/productos/${id}`, datos);
  }

  cambiarPrecio(id: number, precioVenta: number): Observable<ProductoDetalleDTO> {
    return this.http.put<ProductoDetalleDTO>(`/api/productos/${id}/precio`, { precioVenta });
  }

  desactivarProducto(id: number): Observable<void> {
    return this.http.delete<void>(`/api/productos/${id}`);
  }

  /** Vuelve a activar el producto con el precio y el stock que tenía. */
  reactivarProducto(id: number): Observable<ProductoDetalleDTO> {
    return this.http.put<ProductoDetalleDTO>(`/api/productos/${id}/activacion`, null);
  }

  /** Solo las categorías activas. */
  listarCategorias(): Observable<CategoriaDTO[]> {
    return this.http.get<CategoriaDTO[]>('/api/categorias');
  }

  /** También las desactivadas. Solo para el administrador. */
  listarTodasLasCategorias(): Observable<CategoriaDTO[]> {
    return this.http.get<CategoriaDTO[]>('/api/categorias', { params: { incluirDesactivadas: true } });
  }

  /** Crea la categoría si el id es nulo; si no, la actualiza (RF-05). */
  guardarCategoria(id: number | null, datos: CategoriaDTO): Observable<CategoriaDTO> {
    return id === null
      ? this.http.post<CategoriaDTO>('/api/categorias', datos)
      : this.http.put<CategoriaDTO>(`/api/categorias/${id}`, datos);
  }

  desactivarCategoria(id: number): Observable<void> {
    return this.http.delete<void>(`/api/categorias/${id}`);
  }
}
