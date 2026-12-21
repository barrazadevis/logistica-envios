import { Component, computed, input } from '@angular/core';

/** Parte de un límite que ya se usa. Decorativo: las cifras van escritas al lado. */
@Component({
  selector: 'app-medidor',
  host: { 'aria-hidden': 'true' },
  template: `<div [class.excedido]="excedido()" [style.width.%]="ancho()"></div>`,
  styles: `
    :host {
      display: block;
      height: 6px;
      overflow: hidden;
      background: var(--linea);
      border-radius: 3px;
    }
    div {
      height: 100%;
      background: var(--tinta);
      border-radius: inherit;
      transition: width 0.25s ease-out;
    }
    .excedido {
      background: var(--peligro);
    }
  `,
})
export class Medidor {
  readonly valor = input.required<number | null>();
  readonly limite = input.required<number | null>();

  protected readonly excedido = computed(() => (this.valor() ?? 0) > (this.limite() ?? Infinity));
  protected readonly ancho = computed(() => {
    const limite = this.limite();
    return limite ? Math.min(100, ((this.valor() ?? 0) / limite) * 100) : 0;
  });
}
