import {
  afterNextRender,
  computed,
  effect,
  inject,
  Injector,
  resource,
  Signal,
} from '@angular/core';
import { Router } from '@angular/router';
import { ErrorApi } from '../../compartido/errores/error-api';

/** Estado con el que los botones "Imprimir" piden abrir de una vez el diálogo de impresión. */
export const IMPRIMIR_AL_ABRIR = { imprimir: true };

/** Carga una remesa o una factura por número. Debe llamarse al construir la vista. */
export function cargarDocumento<T>(
  numero: Signal<string>,
  consultar: (numero: string) => Promise<T>,
) {
  const documento = resource({
    params: () => numero(),
    loader: ({ params }) => consultar(params),
  });

  return {
    datos: computed(() => (documento.hasValue() ? documento.value() : undefined)),
    error: computed(() => {
      const fallo = documento.error();
      if (!fallo) return null;
      return fallo instanceof ErrorApi ? fallo.message : 'No se pudo cargar el documento.';
    }),
    reintentar: () => documento.reload(),
  };
}

/** Imprime cuando los datos ya están en pantalla, solo si se llegó pulsando un botón de imprimir. */
export function imprimirAlCargar(datos: Signal<unknown>): void {
  const injector = inject(Injector);
  const navegacion = inject(Router).currentNavigation();
  // "imperative" excluye volver con el botón atrás, que conserva el estado de la navegación.
  let pendiente =
    navegacion?.trigger === 'imperative' && navegacion.extras.state?.['imprimir'] === true;

  effect(() => {
    if (!datos() || !pendiente) return;
    pendiente = false;
    afterNextRender(() => window.print(), { injector });
  });
}
