import { Injectable } from '@angular/core';
import { AlmacenSesion } from '../dominio/puertos';
import { Sesion } from '../dominio/sesion';

const CLAVE = 'logistica.sesion';

/** sessionStorage y no localStorage: el token desaparece al cerrar la pestaña. */
@Injectable()
export class AlmacenSesionNavegador extends AlmacenSesion {
  leer(): Sesion | null {
    try {
      const sesion = JSON.parse(sessionStorage.getItem(CLAVE) ?? 'null') as Sesion | null;
      return sesion?.token && sesion.usuario ? sesion : null;
    } catch {
      return null;
    }
  }

  guardar(sesion: Sesion | null): void {
    if (sesion) sessionStorage.setItem(CLAVE, JSON.stringify(sesion));
    else sessionStorage.removeItem(CLAVE);
  }
}
