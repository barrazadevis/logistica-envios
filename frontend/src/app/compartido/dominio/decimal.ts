/**
 * Decimal exacto sobre bigint. `number` es binario: 1.005 * 100 da 100.49999999999999 y
 * redondearía distinto al `decimal` de .NET, mostrando un total que no es el que se factura.
 */
export class Decimal {
  private constructor(
    private readonly unidades: bigint,
    private readonly escala: number,
  ) {}

  static de(valor: number | string): Decimal {
    const partes = /^(\d+)(?:\.(\d+))?$/.exec(String(valor));
    if (!partes) throw new RangeError(`"${valor}" no es un decimal positivo válido.`);

    const decimales = partes[2] ?? '';
    return new Decimal(BigInt(partes[1] + decimales), decimales.length);
  }

  mas(otro: Decimal): Decimal {
    const escala = Math.max(this.escala, otro.escala);
    return new Decimal(this.en(escala) + otro.en(escala), escala);
  }

  menos(otro: Decimal): Decimal {
    const escala = Math.max(this.escala, otro.escala);
    return new Decimal(this.en(escala) - otro.en(escala), escala);
  }

  por(otro: Decimal): Decimal {
    return new Decimal(this.unidades * otro.unidades, this.escala + otro.escala);
  }

  /** El `porcentaje` por ciento de este valor: basta con correr la coma dos lugares. */
  porcentaje(porcentaje: Decimal): Decimal {
    const producto = this.por(porcentaje);
    return new Decimal(producto.unidades, producto.escala + 2);
  }

  /** A centavos; la mitad se aleja de cero, igual que `MidpointRounding.AwayFromZero` en el backend. */
  aCentavos(): Decimal {
    if (this.escala <= 2) return this;

    const divisor = 10n ** BigInt(this.escala - 2);
    return new Decimal((this.unidades + divisor / 2n) / divisor, 2);
  }

  mayorQue(otro: Decimal): boolean {
    const escala = Math.max(this.escala, otro.escala);
    return this.en(escala) > otro.en(escala);
  }

  aNumero(): number {
    return Number(`${this.unidades}e-${this.escala}`);
  }

  private en(escala: number): bigint {
    return this.unidades * 10n ** BigInt(escala - this.escala);
  }
}
