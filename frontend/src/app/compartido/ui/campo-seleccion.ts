import { Component, input, output } from '@angular/core';

export interface Opcion {
  readonly valor: string;
  readonly texto: string;
}

@Component({
  selector: 'app-campo-seleccion',
  host: { class: 'campo' },
  template: `
    <label [for]="idCampo()">{{ etiqueta() }}</label>
    <select
      #lista
      aria-required="true"
      [id]="idCampo()"
      [attr.aria-invalid]="!!error()"
      [attr.aria-describedby]="error() ? idCampo() + '-nota' : null"
      (change)="valorCambiado.emit(lista.value)"
      (blur)="salida.emit()"
    >
      <option value="" disabled [selected]="!valor()">Seleccione…</option>
      @for (opcion of opciones(); track opcion.valor) {
        <option [value]="opcion.valor" [selected]="opcion.valor === valor()">
          {{ opcion.texto }}
        </option>
      }
    </select>
    @if (error(); as nota) {
      <p class="nota error" [id]="idCampo() + '-nota'">{{ nota }}</p>
    }
  `,
})
export class CampoSeleccion {
  readonly idCampo = input.required<string>();
  readonly etiqueta = input.required<string>();
  readonly valor = input.required<string>();
  readonly opciones = input.required<readonly Opcion[]>();
  readonly error = input<string>();

  readonly valorCambiado = output<string>();
  readonly salida = output<void>();
}
