import { Decimal } from '../../compartido/dominio/decimal';

/** Parámetros vigentes, tal como están en la base de datos. Porcentajes en puntos: 19 es 19 %. */
export interface Tarifario {
  readonly tarifaBase: number;
  readonly pesoBaseKg: number;
  readonly valorKgAdicional: number;
  readonly topeValorDeclarado: number;
  readonly limiteVolumenM3: number;
  readonly porcentajeIva: number;
  /** Ordenados; `hasta` está incluido y cada rango empieza donde termina el anterior. */
  readonly rangos: readonly { readonly hasta: number; readonly porcentaje: number }[];
}

export interface Liquidacion {
  readonly valorBruto: number;
  readonly porcentajeRecargo: number;
  readonly cargoValorDeclarado: number;
  readonly subtotal: number;
  readonly porcentajeIva: number;
  readonly iva: number;
  readonly total: number;
}

const formato = new Intl.NumberFormat('es-CO', { maximumFractionDigits: 12 });

export function calcularVolumen(largoM: number, anchoM: number, altoM: number): number {
  return Decimal.de(largoM).por(Decimal.de(anchoM)).por(Decimal.de(altoM)).aNumero();
}

export function calcularValorBruto(tarifario: Tarifario, pesoKg: number): number {
  return valorBruto(tarifario, pesoKg).aNumero();
}

/** Reglas que impiden la venta. El backend aplica las mismas y tiene la última palabra. */
export function bloqueoPorVolumen(tarifario: Tarifario, volumenM3: number): string | null {
  return volumenM3 > tarifario.limiteVolumenM3
    ? `El volumen de ${formato.format(volumenM3)} m³ supera el límite de ${formato.format(tarifario.limiteVolumenM3)} m³.`
    : null;
}

export function bloqueoPorValorDeclarado(tarifario: Tarifario, valor: number): string | null {
  return valor > tarifario.topeValorDeclarado
    ? `El valor declarado supera el tope de $${formato.format(tarifario.topeValorDeclarado)}.`
    : null;
}

/** Estimación para informar al cliente; null si el valor declarado no cae en ningún rango. */
export function liquidar(
  tarifario: Tarifario,
  pesoKg: number,
  valorDeclarado: number,
): Liquidacion | null {
  const rango = tarifario.rangos.find((r) => valorDeclarado <= r.hasta);
  if (!rango || bloqueoPorValorDeclarado(tarifario, valorDeclarado)) return null;

  const bruto = valorBruto(tarifario, pesoKg);
  const cargo = bruto.porcentaje(Decimal.de(rango.porcentaje)).aCentavos();
  const subtotal = bruto.mas(cargo);
  const iva = subtotal.porcentaje(Decimal.de(tarifario.porcentajeIva)).aCentavos();

  return {
    valorBruto: bruto.aNumero(),
    porcentajeRecargo: rango.porcentaje,
    cargoValorDeclarado: cargo.aNumero(),
    subtotal: subtotal.aNumero(),
    porcentajeIva: tarifario.porcentajeIva,
    iva: iva.aNumero(),
    total: subtotal.mas(iva).aNumero(),
  };
}

function valorBruto(tarifario: Tarifario, pesoKg: number): Decimal {
  const base = Decimal.de(tarifario.tarifaBase);
  const peso = Decimal.de(pesoKg);
  const pesoBase = Decimal.de(tarifario.pesoBaseKg);
  if (!peso.mayorQue(pesoBase)) return base.aCentavos();

  // El kilo adicional se cobra en proporción: 5,5 kg paga medio kilo adicional.
  return base.mas(peso.menos(pesoBase).por(Decimal.de(tarifario.valorKgAdicional))).aCentavos();
}
