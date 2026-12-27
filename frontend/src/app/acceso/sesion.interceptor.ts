import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from './auth.service';

/** Si la sesión venció, descarta lo que había en pantalla y vuelve al inicio de sesión (A13, E61). */
export const sesionInterceptor: HttpInterceptorFn = (peticion, siguiente) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const dialogos = inject(MatDialog);

  return siguiente(peticion).pipe(
    catchError((error: unknown) => {
      const vencida =
        error instanceof HttpErrorResponse && error.status === 401 && !peticion.url.startsWith('/api/auth/');
      if (vencida) {
        authService.descartarSesion();
        dialogos.closeAll();
        void router.navigate(['/login'], { queryParams: { vencida: 1 } });
      }
      return throwError(() => error);
    }),
  );
};
