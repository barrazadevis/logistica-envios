import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { SesionStore } from '../autenticacion/aplicacion/sesion.store';

@Component({
  selector: 'app-plantilla',
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  template: `
    <header class="no-imprimir">
      <strong>Logística Envíos</strong>
      <nav aria-label="Principal">
        <a routerLink="/envios/nuevo" routerLinkActive="activo" ariaCurrentWhenActive="page"
          >Registrar envío</a
        >
        <a routerLink="/reporte" routerLinkActive="activo" ariaCurrentWhenActive="page">Reporte</a>
      </nav>
      <div class="usuario">
        <span>{{ sesion.usuario()?.nombreCompleto }}</span>
        <button type="button" (click)="sesion.cerrar()">Salir</button>
      </div>
    </header>
    <main><router-outlet /></main>
  `,
  styles: `
    header {
      display: flex;
      flex-wrap: wrap;
      align-items: center;
      gap: 0.5rem 2rem;
      /* Alinea el encabezado con el contenido, que mide como máximo 80rem. */
      padding: 1rem max(1.5rem, calc((100% - 80rem) / 2 + 1.5rem));
      background: var(--superficie);
      border-bottom: 1px solid var(--linea);
    }
    header strong {
      font-size: 1.15rem;
      letter-spacing: -0.02em;
    }
    nav {
      display: flex;
      gap: 1.25rem;
    }
    nav a {
      padding: 0.35rem 0;
      color: var(--secundario);
      text-decoration: none;
      border-bottom: 2px solid transparent;
    }
    nav a:hover,
    nav a.activo {
      color: var(--tinta);
    }
    nav a.activo {
      border-color: currentcolor;
    }
    .usuario {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      margin-left: auto;
    }
    main {
      max-width: 80rem;
      margin: 0 auto;
      padding: 2rem 1.5rem;
    }
    @media print {
      main {
        max-width: none;
        padding: 0;
      }
    }
  `,
})
export class Plantilla {
  protected readonly sesion = inject(SesionStore);
}
