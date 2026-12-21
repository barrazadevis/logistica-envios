import { Directive, ElementRef, inject, input, output } from '@angular/core';
import { Filtro } from './filtros';

/** Control de teclado y formato: impide escribir lo no permitido y limpia lo que se pega. */
@Directive({
  selector: 'input[appEntradaControlada]',
  host: {
    '(beforeinput)': 'alTeclear($event)',
    '(input)': 'alCambiar($event)',
    '(compositionend)': 'limpiar()',
  },
})
export class EntradaControlada {
  readonly filtro = input.required<Filtro>({ alias: 'appEntradaControlada' });
  readonly valorCambiado = output<string>();

  private readonly campo = inject<ElementRef<HTMLInputElement>>(ElementRef).nativeElement;
  private ultimoValido = '';

  protected alTeclear(evento: InputEvent): void {
    this.ultimoValido = this.campo.value;
    if (evento.inputType !== 'insertText' || evento.isComposing || !evento.data) return;

    const { value, selectionStart, selectionEnd } = this.campo;
    const resultado =
      value.slice(0, selectionStart ?? value.length) +
      evento.data +
      value.slice(selectionEnd ?? value.length);

    // Se compara el largo y no el texto: pasar a mayúsculas es una corrección, no un rechazo.
    const permitido = this.filtro()(resultado);
    if (permitido === null || permitido.length < resultado.length) evento.preventDefault();
  }

  protected alCambiar(evento: Event): void {
    // Mientras se compone una tilde el texto es provisional; se limpia en compositionend.
    if (!(evento as InputEvent).isComposing) this.limpiar();
  }

  /** Cubre lo que no pasa tecla a tecla: pegar, arrastrar y autocompletar. */
  protected limpiar(): void {
    const { value, selectionStart } = this.campo;
    const limpio = this.filtro()(value) ?? this.ultimoValido;

    if (limpio !== value) {
      const cursor = this.filtro()(value.slice(0, selectionStart ?? value.length))?.length;
      this.campo.value = limpio;
      this.campo.setSelectionRange(cursor ?? limpio.length, cursor ?? limpio.length);
    }
    this.ultimoValido = limpio;
    this.valorCambiado.emit(limpio);
  }
}
