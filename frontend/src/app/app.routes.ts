import { Routes } from '@angular/router';
import { conSesionGuard, sinSesionGuard } from './autenticacion/aplicacion/sesion.guard';
import { Plantilla } from './plantilla/plantilla';

export const routes: Routes = [
  {
    path: 'login',
    title: 'Ingresar',
    canActivate: [sinSesionGuard],
    loadComponent: () => import('./autenticacion/presentacion/login').then((m) => m.Login),
  },
  {
    path: '',
    component: Plantilla,
    canActivate: [conSesionGuard],
    // También en los hijos: al navegar entre ellos el padre no se vuelve a evaluar.
    canActivateChild: [conSesionGuard],
    loadChildren: () => import('./envios/envios.routes').then((m) => m.enviosRoutes),
  },
  { path: '**', redirectTo: '' },
];
