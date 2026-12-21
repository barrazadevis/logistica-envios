import { CurrencyPipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, input, resource } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Icono } from '../../compartido/ui/icono';
import { EnviosRepositorio } from '../dominio/repositorios';
import { IMPRIMIR_AL_ABRIR } from './carga-documento';

@Component({
  selector: 'app-reporte',
  imports: [CurrencyPipe, DecimalPipe, RouterLink, Icono],
  templateUrl: './reporte.html',
  styleUrl: './reporte.css',
})
export class Reporte {
  private readonly envios = inject(EnviosRepositorio);

  /** Viene de la URL (?pagina=2), así que al volver de imprimir se conserva la página. */
  readonly pagina = input(1, {
    transform: (valor: string | number | undefined) => {
      const pagina = Number(valor);
      return Number.isInteger(pagina) && pagina > 0 ? pagina : 1;
    },
  });

  protected readonly ventas = resource({
    params: () => this.pagina(),
    loader: ({ params }) => this.envios.listar(params),
  });
  protected readonly datos = computed(() =>
    this.ventas.hasValue() ? this.ventas.value() : undefined,
  );
  protected readonly paginas = computed(() => {
    const datos = this.datos();
    return datos ? Math.max(1, Math.ceil(datos.total / datos.tamano)) : 1;
  });
  protected readonly imprimir = IMPRIMIR_AL_ABRIR;
}
