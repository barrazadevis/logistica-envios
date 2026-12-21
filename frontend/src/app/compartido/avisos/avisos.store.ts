import { effect, Injectable, signal } from '@angular/core';

export interface Aviso {
  readonly tipo: 'error' | 'info';
  readonly mensaje: string;
}

const DURACION_MS = 8000;

@Injectable({ providedIn: 'root' })
export class AvisosStore {
  private readonly _actual = signal<Aviso | null>(null);
  readonly actual = this._actual.asReadonly();

  constructor() {
    // Cada aviso nuevo reinicia la cuenta: onCleanup cancela el temporizador del anterior.
    effect((onCleanup) => {
      if (!this._actual()) return;
      const temporizador = setTimeout(() => this.cerrar(), DURACION_MS);
      onCleanup(() => clearTimeout(temporizador));
    });
  }

  mostrar(tipo: Aviso['tipo'], mensaje: string): void {
    this._actual.set({ tipo, mensaje });
  }

  cerrar(): void {
    this._actual.set(null);
  }
}
