import { Component, input } from '@angular/core';

const TRAZOS = {
  paquete: 'M12 3l8 4.500v9L12 21l-8-4.500v-9zM4 7.500l8 4.500 8-4.500M12 12v9M8 5.250l8 4.500',
  origen: 'M12 21V9M7 14l5-5 5 5M5 4h14',
  destino:
    'M12 21s-7-6.300-7-11.500a7 7 0 0114 0C19 14.700 12 21 12 21zM12 12a2.500 2.500 0 100-5 2.500 2.500 0 000 5z',
  reporte: 'M4 5h16v14H4zM4 10h16M10 10v9',
  imprimir: 'M7 9V4h10v5M7 17H4V9h16v8h-3M7 14h10v6H7z',
  factura: 'M6 3h12v18l-3-2-3 2-3-2-3 2zM9 8h6M9 12h6',
  salir: 'M14 4H5v16h9M10 12h11M17 8l4 4-4 4',
  listo: 'M5 12.500l4.500 4.500L19 7.500',
  mas: 'M12 5v14M5 12h14',
} as const;

export type NombreIcono = keyof typeof TRAZOS;

/** Decorativo: el texto o la etiqueta de al lado es lo que se lee. */
@Component({
  selector: 'app-icono',
  host: { 'aria-hidden': 'true' },
  template: `<svg viewBox="0 0 24 24"><path [attr.d]="trazos[nombre()]" /></svg>`,
  styles: `
    :host {
      display: inline-flex;
      flex: none;
    }
    svg {
      width: 1.2em;
      height: 1.2em;
      fill: none;
      stroke: currentcolor;
      stroke-width: 1.8;
      stroke-linecap: round;
      stroke-linejoin: round;
    }
  `,
})
export class Icono {
  readonly nombre = input.required<NombreIcono>();
  protected readonly trazos = TRAZOS;
}
