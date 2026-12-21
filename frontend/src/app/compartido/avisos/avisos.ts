import { Component, inject } from '@angular/core';
import { AvisosStore } from './avisos.store';

@Component({
  selector: 'app-avisos',
  host: { 'aria-live': 'assertive', class: 'no-imprimir' },
  template: `
    @if (avisos.actual(); as aviso) {
      <div class="aviso" [class.error]="aviso.tipo === 'error'">
        <p>{{ aviso.mensaje }}</p>
        <button type="button" (click)="avisos.cerrar()">Cerrar</button>
      </div>
    }
  `,
  styles: `
    .aviso {
      position: fixed;
      right: 1rem;
      bottom: 1rem;
      z-index: 10;
      display: flex;
      align-items: center;
      gap: 1rem;
      max-width: min(28rem, calc(100vw - 2rem));
      padding: 0.75rem 1rem;
      color: #fff;
      background: var(--negro);
      border: 1px solid #35373a;
      border-radius: var(--radio);
      box-shadow: 0 8px 24px rgb(0 0 0 / 25%);
    }
    .error {
      background: var(--peligro);
    }
    p {
      margin: 0;
    }
    button {
      color: inherit;
      background: none;
      border-color: currentcolor;
    }
  `,
})
export class Avisos {
  protected readonly avisos = inject(AvisosStore);
}
