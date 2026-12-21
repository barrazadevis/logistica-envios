import { TipoDocumento } from './persona';
import { Liquidacion } from './tarifario';

export interface Ciudad {
  readonly codigo: string;
  readonly nombre: string;
}

export interface PersonaRegistrada {
  readonly tipoDocumento: TipoDocumento;
  readonly numeroDocumento: string;
  readonly nombreCompleto: string;
  readonly ciudad: Ciudad;
  readonly direccion: string;
  readonly telefono: string;
}

export interface Envio {
  readonly numeroRemesa: number;
  readonly fechaVenta: string;
  readonly remitente: PersonaRegistrada;
  readonly destinatario: PersonaRegistrada;
  readonly paquete: {
    readonly largoM: number;
    readonly anchoM: number;
    readonly altoM: number;
    readonly volumenM3: number;
    readonly pesoKg: number;
    readonly valorDeclarado: number;
  };
  readonly liquidacion: Liquidacion;
}

/** El titular lo decide el backend y siempre es el remitente. */
export interface Factura {
  readonly numeroRemesa: number;
  readonly fechaVenta: string;
  readonly titular: PersonaRegistrada;
  readonly liquidacion: Liquidacion;
}

export interface Pagina<T> {
  readonly elementos: readonly T[];
  readonly total: number;
  readonly pagina: number;
  readonly tamano: number;
}
