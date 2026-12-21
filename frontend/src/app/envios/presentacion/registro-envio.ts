import { CurrencyPipe, DecimalPipe } from '@angular/common';
import { afterNextRender, Component, computed, ElementRef, inject, Injector } from '@angular/core';
import { Router } from '@angular/router';
import { CampoTexto } from '../../compartido/ui/campo-texto';
import { decimal, pesos } from '../../compartido/ui/filtros';
import { Icono } from '../../compartido/ui/icono';
import { Extremo, RegistroEnvioStore } from '../aplicacion/registro-envio.store';
import { CampoPaquete, DECIMALES_DIMENSION, DECIMALES_PESO } from '../dominio/paquete';
import { FormularioPersona } from './formulario-persona';
import { Medidor } from './medidor';

@Component({
  selector: 'app-registro-envio',
  imports: [CampoTexto, FormularioPersona, Icono, Medidor, CurrencyPipe, DecimalPipe],
  providers: [RegistroEnvioStore],
  templateUrl: './registro-envio.html',
  styleUrl: './registro-envio.css',
  // Al volver a la ventana se consultan las tarifas, por si cambiaron en la base de datos.
  host: { '(window:focus)': 'store.actualizarTarifario()' },
})
export class RegistroEnvio {
  protected readonly store = inject(RegistroEnvioStore);
  private readonly router = inject(Router);
  private readonly injector = inject(Injector);
  private readonly elemento = inject<ElementRef<HTMLElement>>(ElementRef).nativeElement;

  protected readonly extremos: readonly Extremo[] = ['remitente', 'destinatario'];
  protected readonly dimensiones: readonly { campo: CampoPaquete; etiqueta: string }[] = [
    { campo: 'largoM', etiqueta: 'Largo (m)' },
    { campo: 'anchoM', etiqueta: 'Ancho (m)' },
    { campo: 'altoM', etiqueta: 'Alto (m)' },
  ];
  protected readonly filtroDimension = decimal(5, DECIMALES_DIMENSION);
  protected readonly filtroPeso = decimal(5, DECIMALES_PESO);
  protected readonly filtroPesos = pesos(12);

  protected readonly ciudades = computed(() =>
    this.store.ciudades.hasValue()
      ? this.store.ciudades.value().map((c) => ({ valor: c.codigo, texto: c.nombre }))
      : [],
  );
  protected readonly cargaFallida = computed(
    () => !!this.store.tarifario.error() || !!this.store.ciudades.error(),
  );

  protected reintentarCarga(): void {
    if (this.store.tarifario.error()) this.store.tarifario.reload();
    if (this.store.ciudades.error()) this.store.ciudades.reload();
  }

  protected async registrar(evento: Event): Promise<void> {
    evento.preventDefault();

    const envio = await this.store.registrar();
    if (envio) {
      // replaceUrl: "atrás" no debe volver a un formulario ya vendido.
      await this.router.navigate(['/envios', envio.numeroRemesa], { replaceUrl: true });
      return;
    }
    afterNextRender(
      () => this.elemento.querySelector<HTMLElement>('[aria-invalid="true"]')?.focus(),
      { injector: this.injector },
    );
  }
}
