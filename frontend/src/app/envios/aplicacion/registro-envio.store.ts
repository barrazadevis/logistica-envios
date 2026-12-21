import { computed, inject, Injectable, resource, signal } from '@angular/core';
import { AvisosStore } from '../../compartido/avisos/avisos.store';
import { ErrorApi } from '../../compartido/errores/error-api';
import { Envio } from '../dominio/envio';
import { aNumero, CampoPaquete, PAQUETE_VACIO, validarPaquete } from '../dominio/paquete';
import { CampoPersona, DatosPersona, PERSONA_VACIA, validarPersona } from '../dominio/persona';
import { ConfiguracionRepositorio, EnviosRepositorio } from '../dominio/repositorios';
import {
  bloqueoPorValorDeclarado,
  bloqueoPorVolumen,
  calcularValorBruto,
  calcularVolumen,
  liquidar,
} from '../dominio/tarifario';

export type Extremo = 'remitente' | 'destinatario';

const pesos = new Intl.NumberFormat('es-CO', {
  style: 'currency',
  currency: 'COP',
  minimumFractionDigits: 2,
});

type MensajesPorCampo = Readonly<Record<string, string>>;

/**
 * Estado del formulario de venta. Solo se guarda lo que escribe el operador; errores, volumen,
 * bloqueos y liquidación se derivan con computed(), así que no pueden quedar desactualizados.
 * Los campos se identifican igual que en los errores de la API: "remitente.telefono".
 */
@Injectable()
export class RegistroEnvioStore {
  private readonly envios = inject(EnviosRepositorio);
  private readonly configuracion = inject(ConfiguracionRepositorio);
  private readonly avisos = inject(AvisosStore);

  readonly tarifario = resource({ loader: () => this.configuracion.tarifario() });
  readonly ciudades = resource({ loader: () => this.configuracion.ciudades() });

  readonly personas = {
    remitente: signal(PERSONA_VACIA),
    destinatario: signal(PERSONA_VACIA),
  } as const;
  readonly paquete = signal(PAQUETE_VACIO);

  private readonly visitados = signal<ReadonlySet<string>>(new Set());
  private readonly intentado = signal(false);
  private readonly erroresServidor = signal<MensajesPorCampo>({});
  private readonly _enviando = signal(false);
  private readonly _rechazo = signal<string | null>(null);

  readonly enviando = this._enviando.asReadonly();
  /** Motivo por el que el servidor no aceptó la última venta. */
  readonly rechazo = this._rechazo.asReadonly();

  // --- Validación ---

  private readonly erroresLocales = computed<MensajesPorCampo>(() => ({
    ...conPrefijo('remitente', validarPersona(this.personas.remitente())),
    ...conPrefijo('destinatario', validarPersona(this.personas.destinatario())),
    ...conPrefijo('paquete', validarPaquete(this.paquete())),
  }));

  /** Los que ya conviene mostrar: campos visitados, o todos tras intentar registrar. */
  readonly errores = computed<MensajesPorCampo>(() => {
    const visitados = this.visitados();
    const locales = Object.entries(this.erroresLocales()).filter(
      ([campo]) => this.intentado() || visitados.has(campo),
    );
    return { ...this.erroresServidor(), ...Object.fromEntries(locales) };
  });

  // --- Pre-cálculo reactivo ---

  private readonly vigente = computed(() =>
    this.tarifario.hasValue() ? this.tarifario.value() : null,
  );

  readonly volumen = computed(() => {
    const largo = this.medida('largoM');
    const ancho = this.medida('anchoM');
    const alto = this.medida('altoM');
    return largo && ancho && alto ? calcularVolumen(largo, ancho, alto) : null;
  });

  readonly valorDeclarado = computed(() => this.medida('valorDeclarado'));

  readonly limites = computed(() => {
    const tarifario = this.vigente();
    return (
      tarifario && {
        volumenM3: tarifario.limiteVolumenM3,
        valorDeclarado: tarifario.topeValorDeclarado,
      }
    );
  });

  /** Depende solo del peso, por eso se muestra antes de conocer el valor declarado. */
  readonly valorBruto = computed(() => {
    const tarifario = this.vigente();
    const peso = this.medida('pesoKg');
    return tarifario && peso ? calcularValorBruto(tarifario, peso) : null;
  });

  readonly liquidacion = computed(() => {
    const tarifario = this.vigente();
    const peso = this.medida('pesoKg');
    const valor = this.valorDeclarado();
    return tarifario && peso && valor ? liquidar(tarifario, peso, valor) : null;
  });

  /** Reglas de negocio que impiden la venta; se avisan de inmediato, sin esperar al envío. */
  readonly bloqueos = computed(() => {
    const tarifario = this.vigente();
    if (!tarifario) return [];

    const volumen = this.volumen();
    const valor = this.valorDeclarado();
    return [
      volumen === null ? null : bloqueoPorVolumen(tarifario, volumen),
      valor === null ? null : bloqueoPorValorDeclarado(tarifario, valor),
    ].filter((motivo) => motivo !== null);
  });

  /** Los datos incompletos no deshabilitan el botón: al pulsarlo se señala qué falta. */
  readonly puedeIntentar = computed(
    () => !this._enviando() && this.vigente() !== null && this.bloqueos().length === 0,
  );

  // --- Acciones ---

  cambiarPersona(extremo: Extremo, campo: CampoPersona, valor: string): void {
    this.personas[extremo].update((persona): DatosPersona => ({ ...persona, [campo]: valor }));
    this.olvidarErrorServidor(`${extremo}.${campo}`);
  }

  cambiarPaquete(campo: CampoPaquete, valor: string): void {
    this.paquete.update((paquete) => ({ ...paquete, [campo]: valor }));
    this.olvidarErrorServidor(`paquete.${campo}`);
  }

  visitar(campo: string): void {
    this.visitados.update((visitados) => new Set(visitados).add(campo));
  }

  /** Trae las tarifas vigentes sin perder lo escrito; el cálculo se rehace solo. */
  actualizarTarifario(): void {
    if (!this._enviando()) this.tarifario.reload();
  }

  /** Devuelve la venta registrada, o null si no se pudo registrar. */
  async registrar(): Promise<Envio | null> {
    if (!this.puedeIntentar()) return null;
    this.intentado.set(true);
    if (Object.keys(this.erroresLocales()).length > 0) return null;

    const totalInformado = this.liquidacion()?.total;
    this._enviando.set(true);
    this._rechazo.set(null);
    this.erroresServidor.set({});
    try {
      const envio = await this.envios.registrar(
        this.personas.remitente(),
        this.personas.destinatario(),
        this.paquete(),
      );
      if (envio.liquidacion.total !== totalInformado)
        this.avisos.mostrar(
          'info',
          `Las tarifas cambiaron durante el registro: el total es ${pesos.format(envio.liquidacion.total)} y no ${pesos.format(totalInformado ?? 0)}.`,
        );
      return envio;
    } catch (fallo) {
      this.interpretar(fallo);
      return null;
    } finally {
      this._enviando.set(false);
    }
  }

  private interpretar(fallo: unknown): void {
    if (!(fallo instanceof ErrorApi)) {
      this._rechazo.set('No se pudo registrar la venta.');
      return;
    }

    this.erroresServidor.set(fallo.campos);
    // Sin respuesta del servidor no se sabe si la venta quedó registrada.
    this._rechazo.set(
      fallo.estado === 0
        ? 'Se perdió la conexión. Antes de intentarlo de nuevo, revise en el reporte si la venta quedó registrada.'
        : fallo.message,
    );
    // Un 422 con el formulario válido indica que los topes locales están desactualizados.
    if (fallo.estado === 422) this.tarifario.reload();
  }

  private medida(campo: CampoPaquete): number | null {
    return this.erroresLocales()[`paquete.${campo}`] ? null : aNumero(this.paquete()[campo]);
  }

  private olvidarErrorServidor(campo: string): void {
    this.erroresServidor.update((errores) =>
      Object.fromEntries(Object.entries(errores).filter(([otro]) => otro !== campo)),
    );
  }
}

function conPrefijo(prefijo: string, errores: Partial<Record<string, string>>): MensajesPorCampo {
  return Object.fromEntries(
    Object.entries(errores).map(([campo, mensaje]) => [`${prefijo}.${campo}`, mensaje ?? '']),
  );
}
