import { Component, input } from '@angular/core';
import { PersonaRegistrada } from '../dominio/envio';

/** Trayecto del envío: ciudad y dirección de cada extremo, unidos por una línea. */
@Component({
  selector: 'app-ruta',
  template: `
    <div>
      <small>Origen</small>
      <strong>{{ origen().ciudad.nombre }}</strong>
      <span>{{ origen().direccion }}</span>
    </div>
    <i aria-hidden="true"></i>
    <div>
      <small>Destino</small>
      <strong>{{ destino().ciudad.nombre }}</strong>
      <span>{{ destino().direccion }}</span>
    </div>
  `,
  styles: `
    :host {
      display: grid;
      grid-template-columns: auto minmax(3rem, 1fr) auto;
      gap: 1.25rem;
      align-items: center;
    }
    small,
    strong,
    span {
      display: block;
      overflow-wrap: anywhere;
    }
    small,
    span {
      color: var(--secundario);
    }
    strong {
      font-size: 1.25rem;
      letter-spacing: -0.01em;
    }
    i {
      height: 0.75rem;
      background:
        radial-gradient(circle at 0.375rem, var(--tinta) 0.3rem, transparent 0.33rem),
        radial-gradient(
          circle at calc(100% - 0.375rem),
          transparent 0.18rem,
          var(--tinta) 0.2rem 0.33rem,
          transparent 0.36rem
        ),
        repeating-linear-gradient(90deg, var(--borde) 0 6px, transparent 6px 12px) 0.9rem 50% /
          calc(100% - 1.8rem) 2px no-repeat;
    }
    @media (max-width: 40rem) {
      :host {
        grid-template-columns: 1fr;
        gap: 0.75rem;
      }
      i {
        display: none;
      }
    }
  `,
})
export class Ruta {
  readonly origen = input.required<PersonaRegistrada>();
  readonly destino = input.required<PersonaRegistrada>();
}
