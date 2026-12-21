export const TIPOS_DOCUMENTO = ['CC', 'CE', 'NIT', 'Pasaporte'] as const;
export type TipoDocumento = (typeof TIPOS_DOCUMENTO)[number];

export const LONGITUD_MAXIMA_NOMBRE = 50;
export const LONGITUD_MAXIMA_DIRECCION = 150;

/** Lo que el operador ha escrito hasta ahora; puede estar incompleto o ser inválido. */
export interface DatosPersona {
  readonly tipoDocumento: TipoDocumento | '';
  readonly numeroDocumento: string;
  readonly primerNombre: string;
  readonly segundoNombre: string;
  readonly primerApellido: string;
  readonly segundoApellido: string;
  readonly codigoCiudad: string;
  readonly direccion: string;
  readonly telefono: string;
}

export type CampoPersona = keyof DatosPersona;
export type Errores<Campo extends string> = Partial<Record<Campo, string>>;

export const PERSONA_VACIA: DatosPersona = {
  tipoDocumento: '',
  numeroDocumento: '',
  primerNombre: '',
  segundoNombre: '',
  primerApellido: '',
  segundoApellido: '',
  codigoCiudad: '',
  direccion: '',
  telefono: '',
};

const OBLIGATORIO = 'Este campo es obligatorio.';
const NOMBRE = /^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+( [A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+)*$/;
const DIRECCION = /^(?=.*[A-Za-z0-9])[A-Za-z0-9ÁÉÍÓÚÜÑáéíóúüñ #\-.,]+$/;
const TELEFONO = /^[0-9]{7,10}$/;

const DOCUMENTOS: Record<TipoDocumento, { patron: RegExp; regla: string }> = {
  CC: { patron: /^[0-9]{5,10}$/, regla: 'La CC debe tener entre 5 y 10 dígitos.' },
  CE: { patron: /^[0-9]{6,10}$/, regla: 'La CE debe tener entre 6 y 10 dígitos.' },
  NIT: {
    patron: /^[0-9]{9}(-?[0-9])?$/,
    regla: 'El NIT debe tener 9 dígitos, con dígito de verificación opcional (900123456-7).',
  },
  Pasaporte: {
    patron: /^[A-Z0-9]{5,15}$/i,
    regla: 'El pasaporte debe tener entre 5 y 15 letras o números.',
  },
};

/** Mismas reglas que Persona y Documento en el dominio del backend. */
export function validarPersona(persona: DatosPersona): Errores<CampoPersona> {
  return sinVacios({
    tipoDocumento: persona.tipoDocumento ? null : 'Seleccione el tipo de documento.',
    numeroDocumento: validarDocumento(persona.tipoDocumento, persona.numeroDocumento.trim()),
    primerNombre: validarNombre(persona.primerNombre, true),
    segundoNombre: validarNombre(persona.segundoNombre, false),
    primerApellido: validarNombre(persona.primerApellido, true),
    segundoApellido: validarNombre(persona.segundoApellido, false),
    codigoCiudad: persona.codigoCiudad ? null : 'Seleccione la ciudad.',
    direccion: validarDireccion(persona.direccion.trim()),
    telefono: !persona.telefono
      ? OBLIGATORIO
      : TELEFONO.test(persona.telefono)
        ? null
        : 'Debe tener entre 7 y 10 dígitos.',
  });
}

export function sinVacios<Campo extends string>(
  errores: Record<Campo, string | null>,
): Errores<Campo> {
  return Object.fromEntries(
    Object.entries(errores).filter(([, mensaje]) => mensaje !== null),
  ) as Errores<Campo>;
}

function validarDocumento(tipo: TipoDocumento | '', numero: string): string | null {
  if (!numero) return OBLIGATORIO;
  if (!tipo) return null;
  return DOCUMENTOS[tipo].patron.test(numero) ? null : DOCUMENTOS[tipo].regla;
}

function validarNombre(valor: string, obligatorio: boolean): string | null {
  const nombre = valor.trim();
  if (!nombre) return obligatorio ? OBLIGATORIO : null;
  if (nombre.length > LONGITUD_MAXIMA_NOMBRE) return `Máximo ${LONGITUD_MAXIMA_NOMBRE} caracteres.`;
  return NOMBRE.test(nombre) ? null : 'Solo se permiten letras.';
}

function validarDireccion(direccion: string): string | null {
  if (!direccion) return OBLIGATORIO;
  if (direccion.length > LONGITUD_MAXIMA_DIRECCION)
    return `Máximo ${LONGITUD_MAXIMA_DIRECCION} caracteres.`;
  return DIRECCION.test(direccion)
    ? null
    : 'Solo se permiten letras, números, espacios y los signos # - . ,';
}
