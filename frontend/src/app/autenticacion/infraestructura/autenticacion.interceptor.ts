import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { tap } from 'rxjs';
import { API_URL } from '../../compartido/api-url';
import { SesionStore } from '../aplicacion/sesion.store';
import { SIN_SESION } from './autenticacion-http';

/** Adjunta el JWT a cada petición de la API y cierra la sesión si el servidor lo rechaza. */
export const autenticacionInterceptor: HttpInterceptorFn = (peticion, siguiente) => {
  // El token solo viaja a nuestra API, nunca a otro dominio.
  if (!peticion.url.startsWith(`${inject(API_URL)}/`) || peticion.context.get(SIN_SESION))
    return siguiente(peticion);

  const sesion = inject(SesionStore);
  const token = sesion.token();
  const autenticada = token
    ? peticion.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : peticion;

  return siguiente(autenticada).pipe(
    tap({
      error: (fallo: unknown) => {
        // Si el token ya cambió, el 401 es de una petición vieja y no afecta a la sesión nueva.
        if (fallo instanceof HttpErrorResponse && fallo.status === 401 && sesion.token() === token)
          sesion.expirar();
      },
    }),
  );
};
