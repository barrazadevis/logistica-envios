import { Component, input } from '@angular/core';
import { PersonaRegistrada } from '../dominio/envio';

@Component({
  selector: 'app-datos-persona',
  template: `
    <h2>{{ titulo() }}</h2>
    <p class="nombre">{{ persona().nombreCompleto }}</p>
    <p>{{ persona().tipoDocumento }} {{ persona().numeroDocumento }}</p>
    <p>{{ persona().direccion }}</p>
    <p class="ciudad">{{ persona().ciudad.nombre }}</p>
    <p>Tel. {{ persona().telefono }}</p>
  `,
  styles: `
    h2 {
      margin: 0 0 0.25rem;
      font-size: 0.875rem;
      color: var(--secundario);
    }
    p {
      margin: 0;
      overflow-wrap: anywhere;
    }
    .nombre,
    .ciudad {
      font-weight: 700;
    }
  `,
})
export class DatosPersonaVista {
  readonly titulo = input.required<string>();
  readonly persona = input.required<PersonaRegistrada>();
}
