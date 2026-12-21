import { Errores, sinVacios } from './persona';

export const DECIMALES_DIMENSION = 4;
export const DECIMALES_PESO = 3;
export const MEDIDA_MAXIMA = 99_999;

/** Texto tal como lo escribe el operador, con coma o punto decimal. */
export interface DatosPaquete {
  readonly largoM: string;
  readonly anchoM: string;
  readonly altoM: string;
  readonly pesoKg: string;
  readonly valorDeclarado: string;
}

export type CampoPaquete = keyof DatosPaquete;

export const PAQUETE_VACIO: DatosPaquete = {
  largoM: '',
  anchoM: '',
  altoM: '',
  pesoKg: '',
  valorDeclarado: '',
};

export function aNumero(texto: string): number | null {
  const normalizado = texto.trim().replace(',', '.');
  return /^(\d+\.?\d*|\.\d+)$/.test(normalizado) ? Number(normalizado) : null;
}

/** Los topes de volumen y valor declarado no van aquí: dependen del tarifario vigente. */
export function validarPaquete(paquete: DatosPaquete): Errores<CampoPaquete> {
  return sinVacios({
    largoM: validarMedida(paquete.largoM, DECIMALES_DIMENSION),
    anchoM: validarMedida(paquete.anchoM, DECIMALES_DIMENSION),
    altoM: validarMedida(paquete.altoM, DECIMALES_DIMENSION),
    pesoKg: validarMedida(paquete.pesoKg, DECIMALES_PESO),
    valorDeclarado: validarMedida(paquete.valorDeclarado, 0, Number.MAX_SAFE_INTEGER),
  });
}

function validarMedida(texto: string, decimales: number, maximo = MEDIDA_MAXIMA): string | null {
  if (!texto.trim()) return 'Este campo es obligatorio.';

  const valor = aNumero(texto);
  if (valor === null) return 'Escriba un número válido.';
  if (valor <= 0) return 'Debe ser mayor a cero.';
  if (valor > maximo) return `No puede superar ${maximo.toLocaleString('es-CO')}.`;
  if ((texto.trim().split(/[.,]/)[1] ?? '').length > decimales)
    return decimales ? `Máximo ${decimales} decimales.` : 'Debe ser en pesos enteros.';
  return null;
}
