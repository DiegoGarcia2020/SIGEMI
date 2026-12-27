import { registerLocaleData } from '@angular/common';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import localeEsEc from '@angular/common/locales/es-EC';
import {
  ApplicationConfig,
  DEFAULT_CURRENCY_CODE,
  LOCALE_ID,
  inject,
  provideAppInitializer,
  provideBrowserGlobalErrorListeners,
} from '@angular/core';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { catchError, of } from 'rxjs';
import { AuthService } from './acceso/auth.service';
import { sesionInterceptor } from './acceso/sesion.interceptor';
import { routes } from './app.routes';

registerLocaleData(localeEsEc);

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideHttpClient(withInterceptors([sesionInterceptor])),
    provideRouter(routes, withComponentInputBinding()),
    // Al recargar la página se recupera la sesión antes de que AuthGuard decida.
    // Si el servidor no responde, el inicio de sesión muestra el error.
    provideAppInitializer(() =>
      inject(AuthService)
        .consultarSesion()
        .pipe(catchError(() => of(null))),
    ),
    { provide: LOCALE_ID, useValue: 'es-EC' },
    { provide: DEFAULT_CURRENCY_CODE, useValue: 'USD' },
  ],
};
