import { Component, computed, input, output } from '@angular/core';
import { CampoSeleccion, Opcion } from '../../compartido/ui/campo-seleccion';
import { CampoTexto } from '../../compartido/ui/campo-texto';
import {
  alfanumerico,
  direccion,
  Filtro,
  nit,
  soloDigitos,
  soloLetras,
} from '../../compartido/ui/filtros';
import { Icono } from '../../compartido/ui/icono';
import { Extremo } from '../aplicacion/registro-envio.store';
import {
  CampoPersona,
  DatosPersona,
  LONGITUD_MAXIMA_DIRECCION,
  LONGITUD_MAXIMA_NOMBRE,
  TipoDocumento,
  TIPOS_DOCUMENTO,
} from '../dominio/persona';

const FILTRO_DOCUMENTO: Record<TipoDocumento | '', Filtro> = {
  '': alfanumerico(15),
  CC: soloDigitos(10),
  CE: soloDigitos(10),
  NIT: nit,
  Pasaporte: alfanumerico(15),
};

@Component({
  selector: 'app-formulario-persona',
  imports: [CampoTexto, CampoSeleccion, Icono],
  templateUrl: './formulario-persona.html',
})
export class FormularioPersona {
  readonly extremo = input.required<Extremo>();
  readonly persona = input.required<DatosPersona>();
  readonly ciudades = input.required<readonly Opcion[]>();
  /** Todos los errores del formulario, por ruta: "remitente.telefono". */
  readonly errores = input.required<Readonly<Record<string, string>>>();

  readonly cambio = output<{ campo: CampoPersona; valor: string }>();
  readonly salida = output<string>();

  protected readonly esRemitente = computed(() => this.extremo() === 'remitente');
  protected readonly filtroDocumento = computed(
    () => FILTRO_DOCUMENTO[this.persona().tipoDocumento],
  );
  protected readonly tiposDocumento = TIPOS_DOCUMENTO.map((t) => ({ valor: t, texto: t }));
  protected readonly filtroDireccion = direccion(LONGITUD_MAXIMA_DIRECCION);
  protected readonly filtroTelefono = soloDigitos(10);
  protected readonly filtroNombre = soloLetras(LONGITUD_MAXIMA_NOMBRE);

  protected readonly nombres: readonly {
    campo: CampoPersona;
    etiqueta: string;
    opcional: boolean;
  }[] = [
    { campo: 'primerNombre', etiqueta: 'Primer nombre', opcional: false },
    { campo: 'segundoNombre', etiqueta: 'Segundo nombre', opcional: true },
    { campo: 'primerApellido', etiqueta: 'Primer apellido', opcional: false },
    { campo: 'segundoApellido', etiqueta: 'Segundo apellido', opcional: true },
  ];

  protected ruta(campo: CampoPersona): string {
    return `${this.extremo()}.${campo}`;
  }
}
