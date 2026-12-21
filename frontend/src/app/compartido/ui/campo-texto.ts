import { Component, input, output } from '@angular/core';
import { EntradaControlada } from './entrada-controlada';
import { Filtro } from './filtros';

@Component({
  selector: 'app-campo-texto',
  imports: [EntradaControlada],
  host: { class: 'campo' },
  template: `
    <label [for]="idCampo()">
      {{ etiqueta() }}
      @if (opcional()) {
        <small>(opcional)</small>
      }
    </label>
    <input
      type="text"
      autocomplete="off"
      [id]="idCampo()"
      [value]="valor()"
      [appEntradaControlada]="filtro()"
      [attr.inputmode]="teclado()"
      [attr.aria-required]="!opcional()"
      [attr.aria-invalid]="!!error()"
      [attr.aria-describedby]="error() || ayuda() ? idCampo() + '-nota' : null"
      (valorCambiado)="valorCambiado.emit($event)"
      (blur)="salida.emit()"
    />
    @if (error() || ayuda(); as nota) {
      <p class="nota" [class.error]="error()" [id]="idCampo() + '-nota'">{{ nota }}</p>
    }
  `,
})
export class CampoTexto {
  readonly idCampo = input.required<string>();
  readonly etiqueta = input.required<string>();
  readonly valor = input.required<string>();
  readonly filtro = input.required<Filtro>();
  readonly error = input<string>();
  readonly ayuda = input<string>();
  readonly opcional = input(false);
  readonly teclado = input<'text' | 'numeric' | 'decimal'>('text');

  readonly valorCambiado = output<string>();
  readonly salida = output<void>();
}
