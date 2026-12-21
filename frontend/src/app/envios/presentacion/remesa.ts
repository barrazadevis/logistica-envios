import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { Component, inject, input } from '@angular/core';
import { EnviosRepositorio } from '../dominio/repositorios';
import { cargarDocumento, imprimirAlCargar } from './carga-documento';
import { DatosPersonaVista } from './datos-persona';
import { MarcoDocumento } from './marco-documento';

@Component({
  selector: 'app-remesa',
  imports: [CurrencyPipe, DatePipe, DecimalPipe, DatosPersonaVista, MarcoDocumento],
  styleUrl: './documento.css',
  template: `
    <app-marco-documento
      [listo]="!!remesa.datos()"
      [error]="remesa.error()"
      (reintentar)="remesa.reintentar()"
    >
      @if (remesa.datos(); as envio) {
        <header>
          <div>
            <h1>Remesa de envío</h1>
            <p>{{ envio.fechaVenta | date: 'd MMM y, h:mm a' }}</p>
          </div>
          <div>
            <p>Número de remesa</p>
            <p class="numero">{{ envio.numeroRemesa }}</p>
          </div>
        </header>
        <div class="partes">
          <app-datos-persona titulo="Remitente (origen)" [persona]="envio.remitente" />
          <app-datos-persona titulo="Destinatario (destino)" [persona]="envio.destinatario" />
        </div>
        <table>
          <tbody>
            <tr>
              <th scope="row">Peso</th>
              <td>{{ envio.paquete.pesoKg | number: '1.0-3' }} kg</td>
            </tr>
            <tr>
              <th scope="row">Dimensiones (largo × ancho × alto)</th>
              <td>
                {{ envio.paquete.largoM | number: '1.0-4' }} ×
                {{ envio.paquete.anchoM | number: '1.0-4' }} ×
                {{ envio.paquete.altoM | number: '1.0-4' }} m
              </td>
            </tr>
            <tr>
              <th scope="row">Volumen</th>
              <td>{{ envio.paquete.volumenM3 | number: '1.3-12' }} m³</td>
            </tr>
            <tr>
              <th scope="row">Valor declarado</th>
              <td>
                {{ envio.paquete.valorDeclarado | currency: 'COP' : 'symbol-narrow' : '1.0-0' }}
              </td>
            </tr>
          </tbody>
        </table>
      }
    </app-marco-documento>
  `,
})
export class Remesa {
  private readonly envios = inject(EnviosRepositorio);
  readonly numero = input.required<string>();
  protected readonly remesa = cargarDocumento(this.numero, (n) => this.envios.obtener(n));

  constructor() {
    imprimirAlCargar(this.remesa.datos);
  }
}
