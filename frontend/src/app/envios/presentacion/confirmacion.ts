import { CurrencyPipe } from '@angular/common';
import { Component, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Icono } from '../../compartido/ui/icono';
import { EnviosRepositorio } from '../dominio/repositorios';
import { cargarDocumento, IMPRIMIR_AL_ABRIR } from './carga-documento';
import { Ruta } from './ruta';

@Component({
  selector: 'app-confirmacion',
  imports: [CurrencyPipe, RouterLink, Icono, Ruta],
  template: `
    @if (envio.datos(); as venta) {
      <section>
        <h1>
          <span class="listo"><app-icono nombre="listo" /></span>Venta registrada
        </h1>
        <p class="etiqueta">Número de remesa</p>
        <p class="numero destacado">{{ venta.numeroRemesa }}</p>
        <app-ruta [origen]="venta.remitente" [destino]="venta.destinatario" />
        <p class="total">
          Total a pagar
          <strong>{{
            venta.liquidacion.total | currency: 'COP' : 'symbol-narrow' : '1.2-2'
          }}</strong>
        </p>
        <div class="acciones">
          <a class="boton principal" routerLink="remesa" [state]="imprimir"
            ><app-icono nombre="imprimir" />Imprimir Remesa</a
          >
          <a class="boton" routerLink="factura"><app-icono nombre="factura" />Generar Factura</a>
          <a class="boton" routerLink="/envios/nuevo"
            ><app-icono nombre="mas" />Registrar otro envío</a
          >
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
    h1 {
      display: flex;
      gap: 0.75rem;
      align-items: center;
    }
    .listo {
      display: grid;
      place-items: center;
      width: 2.5rem;
      height: 2.5rem;
      color: #fff;
      font-size: 1.25rem;
      background: #1c7c4a;
      border-radius: 50%;
    }
    app-ruta,
    .total {
      padding: 1.25rem 0;
      border-top: 1px dashed var(--borde);
    }
    .total {
      display: flex;
      justify-content: space-between;
      align-items: baseline;
      margin: 0;
    }
    .total strong {
      font-size: 1.5rem;
    }
    section {
      max-width: 50rem;
      margin: 0 auto;
      box-shadow: var(--sombra);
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
