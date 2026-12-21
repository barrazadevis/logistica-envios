import { HttpClient, HttpContext, HttpContextToken } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { API_URL } from '../../compartido/api-url';
import { Autenticador } from '../dominio/puertos';
import { Sesion } from '../dominio/sesion';

/** Marca la petición que no lleva token y cuyo 401 significa "clave errónea", no "sesión vencida". */
export const SIN_SESION = new HttpContextToken<boolean>(() => false);

@Injectable()
export class AutenticacionHttp extends Autenticador {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_URL)}/auth/login`;

  iniciar(nombreUsuario: string, contrasena: string): Promise<Sesion> {
    return firstValueFrom(
      this.http.post<Sesion>(
        this.url,
        { nombreUsuario, contrasena },
        { context: new HttpContext().set(SIN_SESION, true) },
      ),
    );
  }
}
