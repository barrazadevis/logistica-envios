import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AvisosStore } from '../avisos/avisos.store';
import { ErrorApi } from './error-api';

/**
 * Convierte todo fallo HTTP en ErrorApi y avisa de los que ninguna vista puede resolver.
 * Los demás (400, 401, 404, 422) los explica la vista, junto al dato que los causó.
 */
export const erroresInterceptor: HttpInterceptorFn = (peticion, siguiente) => {
  const avisos = inject(AvisosStore);

  return siguiente(peticion).pipe(
    catchError((fallo: unknown) => {
      if (!(fallo instanceof HttpErrorResponse)) return throwError(() => fallo);

      const error = ErrorApi.desde(fallo);
      if (error.estado === 0 || error.estado === 403 || error.estado >= 500)
        avisos.mostrar('error', error.message);
      return throwError(() => error);
    }),
  );
};
