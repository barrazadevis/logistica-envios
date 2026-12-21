/**
 * Devuelve el texto que el campo puede aceptar, o null si la entrada completa debe descartarse.
 * Pegar "300 123 4567" en un teléfono deja "3001234567"; pegar "abc" en un peso no cambia nada.
 */
export type Filtro = (texto: string) => string | null;

export const soloLetras =
  (maximo: number): Filtro =>
  (texto) =>
    texto
      .normalize('NFC')
      .replace(/[^A-Za-zÁÉÍÓÚÜÑáéíóúüñ ]/g, '')
      .replace(/^ +/, '')
      .replace(/ {2,}/g, ' ')
      .slice(0, maximo);

export const soloDigitos =
  (maximo: number): Filtro =>
  (texto) =>
    texto.replace(/[^0-9]/g, '').slice(0, maximo);

export const alfanumerico =
  (maximo: number): Filtro =>
  (texto) =>
    texto
      .toUpperCase()
      .replace(/[^A-Z0-9]/g, '')
      .slice(0, maximo);

export const nit: Filtro = (texto) => texto.replace(/[^0-9-]/g, '').slice(0, 11);

export const direccion =
  (maximo: number): Filtro =>
  (texto) =>
    texto
      .normalize('NFC')
      .replace(/[^A-Za-z0-9ÁÉÍÓÚÜÑáéíóúüñ #\-.,]/g, '')
      .slice(0, maximo);

/** Coma o punto decimal, uno solo. Lo que no encaje se descarta: recortarlo cambiaría la cifra. */
export const decimal = (enteros: number, decimales: number): Filtro => {
  const patron = new RegExp(`^\\d{0,${enteros}}([.,]\\d{0,${decimales}})?$`);
  return (texto) => (patron.test(texto.trim()) ? texto.trim() : null);
};

/** Pesos enteros. Admite pegar "$ 1.200.000,00": quita los centavos antes que los separadores. */
export const pesos =
  (maximo: number): Filtro =>
  (texto) =>
    texto
      .trim()
      .replace(/[.,]\d{0,2}$/, '')
      .replace(/[^0-9]/g, '')
      .slice(0, maximo);
