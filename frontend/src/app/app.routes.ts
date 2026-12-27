import { inject } from '@angular/core';
import { ActivatedRouteSnapshot, Routes } from '@angular/router';
import { AuthGuard } from './acceso/auth.guard';
import { AuthService } from './acceso/auth.service';
import { NombreRol } from './acceso/sesion.dto';
import { MenuComponent } from './compartido/menu.component';
import type { RespaldosComponent } from './reportes/respaldos.component';
import type { VentaComponent } from './ventas/venta.component';

const protegerRuta = (ruta: ActivatedRouteSnapshot) => inject(AuthGuard).canActivate(ruta);
const soloAdministrador: { roles: NombreRol[] } = { roles: ['ADMINISTRADOR'] };

export const routes: Routes = [
  {
    path: 'login',
    title: 'Iniciar sesión, SIGEMI',
    loadComponent: () => import('./acceso/login.component').then((m) => m.LoginComponent),
  },
  {
    path: '',
    component: MenuComponent,
    canActivate: [protegerRuta],
    children: [
      { path: '', pathMatch: 'full', redirectTo: () => inject(AuthService).rutaInicial() },
      {
        path: 'panel',
        title: 'Panel del día, SIGEMI',
        canActivate: [protegerRuta],
        data: soloAdministrador,
        loadComponent: () => import('./reportes/panel.component').then((m) => m.PanelComponent),
      },
      {
        path: 'venta',
        title: 'Vender, SIGEMI',
        canActivate: [protegerRuta],
        canDeactivate: [(venta: VentaComponent) => venta.puedeSalir()],
        loadComponent: () => import('./ventas/venta.component').then((m) => m.VentaComponent),
      },
      {
        path: 'venta/:id/ticket',
        title: 'Ticket, SIGEMI',
        canActivate: [protegerRuta],
        loadComponent: () => import('./ventas/ticket.component').then((m) => m.TicketComponent),
      },
      {
        path: 'ventas',
        title: 'Ventas, SIGEMI',
        canActivate: [protegerRuta],
        data: soloAdministrador,
        loadComponent: () => import('./ventas/anulacion-venta.component').then((m) => m.AnulacionVentaComponent),
      },
      {
        path: 'caja',
        title: 'Caja, SIGEMI',
        canActivate: [protegerRuta],
        loadComponent: () => import('./caja/caja.component').then((m) => m.CajaComponent),
      },
      {
        path: 'productos',
        title: 'Productos, SIGEMI',
        canActivate: [protegerRuta],
        loadComponent: () => import('./productos/productos.component').then((m) => m.ProductosComponent),
      },
      {
        path: 'categorias',
        title: 'Categorías, SIGEMI',
        canActivate: [protegerRuta],
        data: soloAdministrador,
        loadComponent: () => import('./productos/categorias.component').then((m) => m.CategoriasComponent),
      },
      {
        path: 'ingresos',
        title: 'Ingresos, SIGEMI',
        canActivate: [protegerRuta],
        data: soloAdministrador,
        loadComponent: () => import('./inventario/ingresos.component').then((m) => m.IngresosComponent),
      },
      {
        path: 'movimientos',
        title: 'Bajas y paquetes, SIGEMI',
        canActivate: [protegerRuta],
        loadComponent: () => import('./inventario/movimientos.component').then((m) => m.MovimientosComponent),
      },
      {
        path: 'solicitudes',
        title: 'Solicitados, SIGEMI',
        canActivate: [protegerRuta],
        loadComponent: () => import('./inventario/solicitudes.component').then((m) => m.SolicitudesComponent),
      },
      {
        path: 'proveedores',
        title: 'Proveedores, SIGEMI',
        canActivate: [protegerRuta],
        data: soloAdministrador,
        loadComponent: () => import('./inventario/proveedores.component').then((m) => m.ProveedoresComponent),
      },
      {
        path: 'reportes',
        title: 'Reportes, SIGEMI',
        canActivate: [protegerRuta],
        data: soloAdministrador,
        loadComponent: () => import('./reportes/reportes.component').then((m) => m.ReportesComponent),
      },
      {
        path: 'usuarios',
        title: 'Usuarios, SIGEMI',
        canActivate: [protegerRuta],
        data: soloAdministrador,
        loadComponent: () => import('./acceso/usuarios.component').then((m) => m.UsuariosComponent),
      },
      {
        path: 'respaldos',
        title: 'Respaldos, SIGEMI',
        canActivate: [protegerRuta],
        data: soloAdministrador,
        canDeactivate: [(respaldos: RespaldosComponent) => respaldos.puedeSalir()],
        loadComponent: () => import('./reportes/respaldos.component').then((m) => m.RespaldosComponent),
      },
    ],
  },
  { path: '**', redirectTo: '' },
];
