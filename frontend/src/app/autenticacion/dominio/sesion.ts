export interface Sesion {
  readonly token: string;
  /** Fecha ISO en que vence el token. */
  readonly expiraEn: string;
  readonly usuario: {
    readonly nombreUsuario: string;
    readonly nombreCompleto: string;
    readonly rol: string;
  };
}

export function estaVigente(sesion: Sesion | null, ahora = Date.now()): sesion is Sesion {
  // Una fecha ilegible da NaN y la comparación, false: se trata como vencida.
  return sesion !== null && Date.parse(sesion.expiraEn) > ahora;
}
