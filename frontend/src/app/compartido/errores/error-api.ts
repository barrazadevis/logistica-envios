import { HttpErrorResponse } from '@angular/common/http';

/** Error de la API ya interpretado, para que las vistas no dependan de HTTP ni de ProblemDetails. */
export class ErrorApi extends Error {
  constructor(
    readonly estado: number,
    mensaje: string,
    /** Mensaje por campo, con la misma ruta que usa el formulario: "remitente.telefono". */
    readonly campos: Readonly<Record<string, string>> = {},
  ) {
    super(mensaje);
    this.name = 'ErrorApi';
  }

  static desde(respuesta: HttpErrorResponse): ErrorApi {
    if (respuesta.status === 0)
      return new ErrorApi(0, 'No hay conexión con el servidor. Intente de nuevo en un momento.');

    // El cuerpo puede no ser ProblemDetails, por ejemplo si responde un proxy intermedio.
    const problema = (typeof respuesta.error === 'object' ? respuesta.error : null) as {
      detail?: string;
      errors?: Record<string, string[]>;
    } | null;

    const campos = Object.fromEntries(
      Object.entries(problema?.errors ?? {}).map(([campo, mensajes]) => [campo, mensajes[0]]),
    );
    return new ErrorApi(
      respuesta.status,
      problema?.detail ?? mensajePorEstado(respuesta.status),
      campos,
    );
  }
}

function mensajePorEstado(estado: number): string {
  switch (estado) {
    case 400:
      return 'Hay datos inválidos. Revise los campos marcados.';
    case 401:
      return 'Debe iniciar sesión.';
    case 403:
      return 'Su usuario no tiene permiso para esta operación.';
    case 404:
      return 'No se encontró la información solicitada.';
    default:
      return 'Ocurrió un error inesperado en el servidor.';
  }
}
