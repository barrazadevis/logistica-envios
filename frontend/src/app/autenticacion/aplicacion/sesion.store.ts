import { computed, effect, inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { AlmacenSesion, Autenticador } from '../dominio/puertos';
import { estaVigente, Sesion } from '../dominio/sesion';

/** setTimeout guarda la espera en 32 bits; una mayor se dispararía de inmediato. */
const ESPERA_MAXIMA_MS = 2 ** 31 - 1;

@Injectable({ providedIn: 'root' })
export class SesionStore {
  private readonly autenticador = inject(Autenticador);
  private readonly almacen = inject(AlmacenSesion);
  private readonly router = inject(Router);

  private readonly sesion = signal<Sesion | null>(this.recuperar());

  readonly token = computed(() => this.sesion()?.token ?? null);
  readonly usuario = computed(() => this.sesion()?.usuario ?? null);

  constructor() {
    effect(() => this.almacen.guardar(this.sesion()));

    // Cierra la sesión justo al vencer, sin esperar a que una petición reciba el 401.
    effect((onCleanup) => {
      const sesion = this.sesion();
      if (!sesion) return;

      const espera = Math.min(Date.parse(sesion.expiraEn) - Date.now(), ESPERA_MAXIMA_MS);
      const temporizador = setTimeout(() => this.expirar(), espera);
      onCleanup(() => clearTimeout(temporizador));
    });
  }

  /** Método y no computed: depende de la hora actual, que no es una señal. */
  estaVigente(): boolean {
    return estaVigente(this.sesion());
  }

  async iniciar(nombreUsuario: string, contrasena: string): Promise<void> {
    this.sesion.set(await this.autenticador.iniciar(nombreUsuario, contrasena));
  }

  cerrar(): void {
    this.sesion.set(null);
    void this.router.navigateByUrl('/login');
  }

  /** Lleva al login y recuerda la página para volver a ella. */
  expirar(): void {
    this.sesion.set(null);
    if (this.router.url.startsWith('/login')) return;
    void this.router.navigate(['/login'], {
      queryParams: { motivo: 'expirada', volver: this.router.url },
    });
  }

  private recuperar(): Sesion | null {
    const guardada = this.almacen.leer();
    return estaVigente(guardada) ? guardada : null;
  }
}
