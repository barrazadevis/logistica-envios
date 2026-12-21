import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { SesionStore } from './sesion.store';

export const conSesionGuard: CanActivateFn = (_ruta, estado) =>
  inject(SesionStore).estaVigente() ||
  inject(Router).createUrlTree(['/login'], {
    queryParams: estado.url === '/' ? {} : { volver: estado.url },
  });

export const sinSesionGuard: CanActivateFn = () =>
  !inject(SesionStore).estaVigente() || inject(Router).createUrlTree(['/']);
