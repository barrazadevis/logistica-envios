import { CurrencyPipe } from '@angular/common';
import { Component, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { EnviosRepositorio } from '../dominio/repositorios';
import { cargarDocumento, IMPRIMIR_AL_ABRIR } from './carga-documento';

@Component({
  selector: 'app-confirmacion',
  imports: [CurrencyPipe, RouterLink],
  template: `
    @if (envio.datos(); as venta) {
      <section>
        <h1>Venta registrada</h1>
        <p class="etiqueta">Número de remesa</p>
        <p class="numero destacado">{{ venta.numeroRemesa }}</p>
        <p>
          De {{ venta.remitente.ciudad.nombre }} a {{ venta.destinatario.ciudad.nombre }}. Total a
          pagar:
          <strong>{{
            venta.liquidacion.total | currency: 'COP' : 'symbol-narrow' : '1.2-2'
          }}</strong>
        </p>
        <div class="acciones">
          <a class="boton principal" routerLink="remesa" [state]="imprimir">Imprimir Remesa</a>
          <a class="boton" routerLink="factura">Generar Factura</a>
          <a class="boton" routerLink="/envios/nuevo">Registrar otro envío</a>
        </div>
      </section>
    } @else if (envio.error()) {
      <p class="mensaje error" role="alert">
        {{ envio.error() }}
        <button type="button" (click)="envio.reintentar()">Reintentar</button>
      </p>
    } @else {
      <p role="status">Cargando…</p>
    }
  `,
  styles: `
    section {
      padding: clamp(1.5rem, 5vw, 3.5rem);
      background: var(--superficie);
      border: 1px solid var(--linea);
      border-radius: var(--radio);
    }
    .etiqueta {
      margin: 2rem 0 0;
      color: var(--secundario);
    }
    .numero {
      margin: 0 0 1rem;
      font-size: clamp(3rem, 12vw, 6rem);
      font-weight: 700;
      letter-spacing: -0.03em;
      line-height: 1.1;
    }
    .acciones {
      display: flex;
      flex-wrap: wrap;
      gap: 0.75rem;
      margin-top: 1.5rem;
    }
  `,
})
export class Confirmacion {
  private readonly envios = inject(EnviosRepositorio);
  readonly numero = input.required<string>();
  protected readonly envio = cargarDocumento(this.numero, (n) => this.envios.obtener(n));
  protected readonly imprimir = IMPRIMIR_AL_ABRIR;
}
