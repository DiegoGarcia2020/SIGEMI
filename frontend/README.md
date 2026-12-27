# Interfaz de SIGEMI

Angular 22 y Angular Material. Habla con la API de `../backend`.

## Ejecutar en desarrollo

1. Arranca el backend (puerto 8080).
2. La primera vez: `npm install`.
3. `npm start` y abre <http://127.0.0.1:4200>.

`proxy.conf.json` envía `/api` al backend, así la cookie de sesión y el token CSRF funcionan igual que en producción.

Angular 22 pide Node 22.22.3, 24.15 o 26 (o posteriores de esas versiones). Con Node 25 funciona, pero muestra avisos.

## Comprobar

- `npm test -- --watch=false`: pruebas unitarias.
- `npm run build`: compila en `dist/`.
- `npx prettier --write "src/**/*.{ts,html,scss}"`: aplica el formato.

## Carpetas (A13, E31)

`acceso`, `productos`, `inventario`, `ventas`, `caja`, `reportes` y `compartido`. Las pantallas no usan `HttpClient`:
llaman a los servicios `...ApiService`. Para agregar una pantalla se añade su ruta en `app.routes.ts` y su opción en
`compartido/menu.component.ts`.
