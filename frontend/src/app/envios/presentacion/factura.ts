import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { Component, inject, input } from '@angular/core';
import { EnviosRepositorio } from '../dominio/repositorios';
import { cargarDocumento, imprimirAlCargar } from './carga-documento';
import { DatosPersonaVista } from './datos-persona';
import { MarcoDocumento } from './marco-documento';

@Component({
  selector: 'app-factura',
  imports: [CurrencyPipe, DatePipe, DecimalPipe, DatosPersonaVista, MarcoDocumento],
  styleUrl: './documento.css',
  template: `
    <app-marco-documento
      [listo]="!!factura.datos()"
      [error]="factura.error()"
      (reintentar)="factura.reintentar()"
    >
      @if (factura.datos(); as venta) {
        @let valores = venta.liquidacion;
        <header>
          <div>
            <h1>Factura de venta</h1>
            <p>{{ venta.fechaVenta | date: 'd MMM y, h:mm a' }}</p>
          </div>
          <div>
            <p>Remesa</p>
            <p class="numero">{{ venta.numeroRemesa }}</p>
          </div>
        </header>
        <div class="partes">
          <app-datos-persona titulo="Facturado a (remitente)" [persona]="venta.titular" />
        </div>
        <table>
          <tbody>
            <tr>
              <th scope="row">Valor bruto</th>
              <td>{{ valores.valorBruto | currency: 'COP' : 'symbol-narrow' : '1.2-2' }}</td>
            </tr>
            <tr>
              <th scope="row">
                Cargo por valor declarado ({{ valores.porcentajeRecargo | number }}&nbsp;%)
              </th>
              <td>
                {{ valores.cargoValorDeclarado | currency: 'COP' : 'symbol-narrow' : '1.2-2' }}
              </td>
            </tr>
            <tr>
              <th scope="row">Subtotal</th>
              <td>{{ valores.subtotal | currency: 'COP' : 'symbol-narrow' : '1.2-2' }}</td>
            </tr>
            <tr>
              <th scope="row">IVA ({{ valores.porcentajeIva | number }}&nbsp;%)</th>
              <td>{{ valores.iva | currency: 'COP' : 'symbol-narrow' : '1.2-2' }}</td>
            </tr>
            <tr class="total">
              <th scope="row">Total a pagar</th>
              <td>{{ valores.total | currency: 'COP' : 'symbol-narrow' : '1.2-2' }}</td>
            </tr>
          </tbody>
        </table>
      }
    </app-marco-documento>
  `,
})
export class FacturaVista {
  private readonly envios = inject(EnviosRepositorio);
  readonly numero = input.required<string>();
  protected readonly factura = cargarDocumento(this.numero, (n) => this.envios.obtenerFactura(n));

  constructor() {
    imprimirAlCargar(this.factura.datos);
  }
}
