import {
  bloqueoPorValorDeclarado,
  bloqueoPorVolumen,
  calcularValorBruto,
  calcularVolumen,
  liquidar,
  Tarifario,
} from './tarifario';

const TARIFARIO: Tarifario = {
  tarifaBase: 45_000,
  pesoBaseKg: 5,
  valorKgAdicional: 2_000,
  topeValorDeclarado: 1_500_000,
  limiteVolumenM3: 1.2,
  porcentajeIva: 19,
  rangos: [
    { hasta: 100_000, porcentaje: 1 },
    { hasta: 500_000, porcentaje: 1.5 },
    { hasta: 750_000, porcentaje: 2.5 },
    { hasta: 1_000_000, porcentaje: 3 },
    { hasta: 1_500_000, porcentaje: 4 },
  ],
};

describe('Tarifario', () => {
  it.each([
    { peso: 4, valor: 80_000, bruto: 45_000, cargo: 450, iva: 8_635.5, total: 54_085.5 },
    { peso: 8, valor: 600_000, bruto: 51_000, cargo: 1_275, iva: 9_932.25, total: 62_207.25 },
    { peso: 15, valor: 1_200_000, bruto: 65_000, cargo: 2_600, iva: 12_844, total: 80_444 },
  ])(
    'liquida el ejemplo del enunciado de $peso kg',
    ({ peso, valor, bruto, cargo, iva, total }) => {
      expect(liquidar(TARIFARIO, peso, valor)).toMatchObject({
        valorBruto: bruto,
        cargoValorDeclarado: cargo,
        iva,
        total,
      });
    },
  );

  it.each([
    [100_000, 1],
    [100_001, 1.5],
    [500_000, 1.5],
    [500_001, 2.5],
    [750_000, 2.5],
    [750_001, 3],
    [1_000_000, 3],
    [1_000_001, 4],
    [1_500_000, 4],
  ])('un valor declarado de %i paga el %d %%', (valor, porcentaje) => {
    expect(liquidar(TARIFARIO, 1, valor)?.porcentajeRecargo).toBe(porcentaje);
  });

  it('cobra en proporción la fracción de kilo adicional', () => {
    expect(calcularValorBruto(TARIFARIO, 5)).toBe(45_000);
    expect(calcularValorBruto(TARIFARIO, 5.5)).toBe(46_000);
  });

  it('redondea la mitad de centavo hacia arriba, como el backend', () => {
    // 1,5 % de 1.005 = 15,075: con number el resultado binario redondearía a 15,07.
    const tarifario = { ...TARIFARIO, tarifaBase: 1_005 };
    expect(liquidar(tarifario, 1, 200_000)?.cargoValorDeclarado).toBe(15.08);
  });

  it('usa los parámetros recibidos y no valores fijos', () => {
    const tarifario = { ...TARIFARIO, tarifaBase: 50_000, porcentajeIva: 10 };
    expect(liquidar(tarifario, 1, 100_000)?.total).toBe(55_550);
  });

  it('bloquea por encima del tope de valor declarado', () => {
    expect(bloqueoPorValorDeclarado(TARIFARIO, 1_500_000)).toBeNull();
    expect(bloqueoPorValorDeclarado(TARIFARIO, 1_500_001)).toContain('$1.500.000');
    expect(liquidar(TARIFARIO, 1, 1_500_001)).toBeNull();
  });

  it('bloquea por encima del límite de volumen, sin error de coma flotante', () => {
    // 0.1 * 3 * 4 da 1.2000000000000002 con number y bloquearía una venta válida.
    expect(calcularVolumen(0.1, 3, 4)).toBe(1.2);
    expect(bloqueoPorVolumen(TARIFARIO, 1.2)).toBeNull();
    expect(bloqueoPorVolumen(TARIFARIO, calcularVolumen(1.5, 1, 0.9))).toContain('1,35 m³');
  });
});
