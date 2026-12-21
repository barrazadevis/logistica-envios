import { DATE_PIPE_DEFAULT_OPTIONS, registerLocaleData } from '@angular/common';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import localeEsCo from '@angular/common/locales/es-CO';
import { ApplicationConfig, LOCALE_ID, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { routes } from './app.routes';
import { AlmacenSesion, Autenticador } from './autenticacion/dominio/puertos';
import { AlmacenSesionNavegador } from './autenticacion/infraestructura/almacen-sesion-navegador';
import { AutenticacionHttp } from './autenticacion/infraestructura/autenticacion-http';
import { autenticacionInterceptor } from './autenticacion/infraestructura/autenticacion.interceptor';
import { erroresInterceptor } from './compartido/errores/errores.interceptor';

registerLocaleData(localeEsCo);

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes, withComponentInputBinding()),
    // La respuesta los recorre al revés: primero se atiende el 401 y luego se traduce el error.
    provideHttpClient(withInterceptors([erroresInterceptor, autenticacionInterceptor])),
    { provide: Autenticador, useClass: AutenticacionHttp },
    { provide: AlmacenSesion, useClass: AlmacenSesionNavegador },
    { provide: LOCALE_ID, useValue: 'es-CO' },
    // Hora de Colombia en los documentos, sin importar la zona del equipo.
    { provide: DATE_PIPE_DEFAULT_OPTIONS, useValue: { timezone: '-0500' } },
  ],
};
