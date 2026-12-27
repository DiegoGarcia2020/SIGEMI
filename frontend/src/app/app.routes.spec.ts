import { routes } from './app.routes';

// Rutas y roles del A10 (sección 2.9). C = también el cajero.
const RUTAS: [string, 'A' | 'AC'][] = [
  ['panel', 'A'],
  ['venta', 'AC'],
  ['venta/:id/ticket', 'AC'],
  ['ventas', 'A'],
  ['caja', 'AC'],
  ['productos', 'AC'],
  ['categorias', 'A'],
  ['ingresos', 'A'],
  ['movimientos', 'AC'],
  ['solicitudes', 'AC'],
  ['proveedores', 'A'],
  ['reportes', 'A'],
  ['usuarios', 'A'],
  ['respaldos', 'A'],
];

describe('Rutas (RF-03)', () => {
  it.each(RUTAS)('/%s es para %s', (path, roles) => {
    const ruta = routes.flatMap((grupo) => grupo.children ?? []).find((otra) => otra.path === path)!;
    expect(ruta.canActivate?.length).toBe(1);
    expect(ruta.data?.['roles']).toEqual(roles === 'A' ? ['ADMINISTRADOR'] : undefined);
  });
});
