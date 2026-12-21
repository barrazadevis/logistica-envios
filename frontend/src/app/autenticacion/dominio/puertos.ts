import { Sesion } from './sesion';

export abstract class Autenticador {
  abstract iniciar(nombreUsuario: string, contrasena: string): Promise<Sesion>;
}

export abstract class AlmacenSesion {
  abstract leer(): Sesion | null;
  abstract guardar(sesion: Sesion | null): void;
}
