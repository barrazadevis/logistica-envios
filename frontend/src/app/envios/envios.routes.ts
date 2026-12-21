import { Routes } from '@angular/router';
import { ConfiguracionRepositorio, EnviosRepositorio } from './dominio/repositorios';
import { ConfiguracionHttp } from './infraestructura/configuracion-http';
import { EnviosHttp } from './infraestructura/envios-http';

/** Contexto de envíos: aquí se conectan sus puertos con los adaptadores HTTP. */
export const enviosRoutes: Routes = [
  {
    path: '',
    providers: [
      { provide: EnviosRepositorio, useClass: EnviosHttp },
      { provide: ConfiguracionRepositorio, useClass: ConfiguracionHttp },
    ],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'envios/nuevo' },
      {
        path: 'envios/nuevo',
        title: 'Registrar envío',
        loadComponent: () => import('./presentacion/registro-envio').then((m) => m.RegistroEnvio),
      },
      {
        path: 'envios/:numero',
        title: 'Venta registrada',
        loadComponent: () => import('./presentacion/confirmacion').then((m) => m.Confirmacion),
      },
      {
        path: 'envios/:numero/remesa',
        title: 'Remesa',
        loadComponent: () => import('./presentacion/remesa').then((m) => m.Remesa),
      },
      {
        path: 'envios/:numero/factura',
        title: 'Factura',
        loadComponent: () => import('./presentacion/factura').then((m) => m.FacturaVista),
      },
      {
        path: 'reporte',
        title: 'Reporte de ventas',
        loadComponent: () => import('./presentacion/reporte').then((m) => m.Reporte),
      },
    ],
  },
];
