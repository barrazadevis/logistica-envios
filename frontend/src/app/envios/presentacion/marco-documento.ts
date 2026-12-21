import { Location } from '@angular/common';
import { Component, inject, input, output } from '@angular/core';
import { Icono } from '../../compartido/ui/icono';

/** Lo común a remesa y factura: barra de acciones, estados de carga y hoja imprimible. */
@Component({
  selector: 'app-marco-documento',
  imports: [Icono],
  template: `
    <div class="acciones no-imprimir">
      <button type="button" (click)="ubicacion.back()">Volver</button>
      @if (listo()) {
        <button type="button" class="principal" (click)="imprimir()">
          <app-icono nombre="imprimir" />Imprimir
        </button>
      }
    </div>
    @if (listo()) {
      <article><ng-content /></article>
    } @else if (error()) {
      <p class="mensaje error" role="alert">
        {{ error() }}
        <button type="button" (click)="reintentar.emit()">Reintentar</button>
      </p>
    } @else {
      <p role="status">Cargando…</p>
    }
  `,
  styles: `
    :host {
      display: block;
      max-width: 50rem;
      margin: 0 auto;
    }
    .acciones {
      display: flex;
      gap: 0.75rem;
      margin-bottom: 1rem;
    }
    article {
      padding: 2rem;
      background: #fff;
      border: 1px solid var(--linea);
      border-radius: var(--radio);
      box-shadow: var(--sombra);
    }
    @media print {
      :host {
        max-width: none;
      }
      article {
        padding: 0;
        border: 0;
        box-shadow: none;
      }
    }
  `,
})
export class MarcoDocumento {
  protected readonly ubicacion = inject(Location);
  readonly listo = input.required<boolean>();
  readonly error = input<string | null>(null);
  readonly reintentar = output<void>();

  protected imprimir(): void {
    window.print();
  }
}
