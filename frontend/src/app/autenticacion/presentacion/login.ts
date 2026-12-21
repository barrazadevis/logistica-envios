import { Component, computed, inject, input, signal } from '@angular/core';
import { Router } from '@angular/router';
import { ErrorApi } from '../../compartido/errores/error-api';
import { Icono } from '../../compartido/ui/icono';
import { SesionStore } from '../aplicacion/sesion.store';

@Component({
  selector: 'app-login',
  imports: [Icono],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  private readonly sesion = inject(SesionStore);
  private readonly router = inject(Router);

  /** Parámetros de la URL, enlazados por el router. */
  readonly volver = input<string>();
  readonly motivo = input<string>();

  protected readonly usuario = signal('');
  protected readonly contrasena = signal('');
  protected readonly enviando = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly completo = computed(() => !!this.usuario().trim() && !!this.contrasena());

  protected async entrar(evento: Event): Promise<void> {
    evento.preventDefault();
    if (this.enviando()) return;
    if (!this.completo()) {
      this.error.set('Escriba su usuario y su contraseña.');
      return;
    }

    this.enviando.set(true);
    this.error.set(null);
    try {
      await this.sesion.iniciar(this.usuario().trim(), this.contrasena());
      await this.router.navigateByUrl(this.volver() ?? '/');
    } catch (fallo) {
      this.contrasena.set('');
      this.error.set(fallo instanceof ErrorApi ? fallo.message : 'No se pudo iniciar sesión.');
    } finally {
      this.enviando.set(false);
    }
  }
}
