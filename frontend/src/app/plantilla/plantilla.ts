import { Component, computed, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { SesionStore } from '../autenticacion/aplicacion/sesion.store';
import { Icono } from '../compartido/ui/icono';

@Component({
  selector: 'app-plantilla',
  imports: [RouterLink, RouterLinkActive, RouterOutlet, Icono],
  templateUrl: './plantilla.html',
  styleUrl: './plantilla.css',
})
export class Plantilla {
  protected readonly sesion = inject(SesionStore);

  protected readonly iniciales = computed(() =>
    (this.sesion.usuario()?.nombreCompleto ?? '')
      .split(' ')
      .slice(0, 2)
      .map((palabra) => palabra.charAt(0))
      .join(''),
  );
}
