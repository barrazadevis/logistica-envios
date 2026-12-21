import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { EntradaControlada } from './entrada-controlada';
import {
  alfanumerico,
  decimal,
  direccion,
  Filtro,
  nit,
  pesos,
  soloDigitos,
  soloLetras,
} from './filtros';

@Component({
  imports: [EntradaControlada],
  template: `<input [appEntradaControlada]="filtro()" (valorCambiado)="valor.set($event)" />`,
})
class Anfitrion {
  readonly filtro = signal<Filtro>(soloDigitos(10));
  readonly valor = signal('');
}

function montar(filtro: Filtro) {
  const fixture = TestBed.createComponent(Anfitrion);
  fixture.componentInstance.filtro.set(filtro);
  fixture.detectChanges();
  const campo = (fixture.nativeElement as HTMLElement).querySelector('input')!;

  /** Reproduce lo que hace el navegador: si beforeinput se cancela, el texto no se inserta. */
  const insertar = (texto: string, inputType: string) => {
    const permitido = campo.dispatchEvent(
      new InputEvent('beforeinput', { data: texto, inputType, cancelable: true }),
    );
    if (!permitido) return;
    campo.setRangeText(texto, campo.selectionStart!, campo.selectionEnd!, 'end');
    campo.dispatchEvent(new InputEvent('input', { data: texto, inputType }));
  };

  return {
    campo,
    valor: fixture.componentInstance.valor,
    teclear: (texto: string) => [...texto].forEach((tecla) => insertar(tecla, 'insertText')),
    pegar: (texto: string) => insertar(texto, 'insertFromPaste'),
  };
}

describe('EntradaControlada', () => {
  it.each([
    ['teléfono', soloDigitos(10), '300a 123-4567 89', '3001234567'],
    ['nombre', soloLetras(50), ' M4aría  Peña!', 'María Peña'],
    ['dirección', direccion(150), 'Cl. 10 # 20-30 @$', 'Cl. 10 # 20-30 '],
    ['decimal', decimal(5, 3), '-1,2.3e456', '1,234'],
    ['pesos', pesos(12), '80.000,5', '800005'],
    ['NIT', nit, '900.123.456-7', '900123456-7'],
    ['pasaporte', alfanumerico(15), 'ab-12 3', 'AB123'],
  ] as const)('al teclear en %s descarta lo no permitido', (_, filtro, entrada, esperado) => {
    const { campo, valor, teclear } = montar(filtro);
    teclear(entrada);
    expect(campo.value).toBe(esperado);
    expect(valor()).toBe(esperado);
  });

  it('limpia un teléfono pegado con espacios', () => {
    const { valor, pegar } = montar(soloDigitos(10));
    pegar('300 123 4567');
    expect(valor()).toBe('3001234567');
  });

  it('al pegar pesos con formato no convierte los centavos en cifras', () => {
    const { valor, pegar } = montar(pesos(12));
    pegar('$ 1.200.000,00');
    expect(valor()).toBe('1200000');
  });

  it('descarta un decimal pegado que no encaja y conserva el anterior', () => {
    const { campo, valor, teclear, pegar } = montar(decimal(5, 3));
    teclear('2,5');
    pegar('kg');
    expect(campo.value).toBe('2,5');
    expect(valor()).toBe('2,5');
  });
});
