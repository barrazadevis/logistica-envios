import { aNumero, PAQUETE_VACIO, validarPaquete } from './paquete';
import { DatosPersona, PERSONA_VACIA, validarPersona } from './persona';

const PERSONA: DatosPersona = {
  tipoDocumento: 'CC',
  numeroDocumento: '1020304050',
  primerNombre: 'José',
  segundoNombre: '',
  primerApellido: 'De la Peña',
  segundoApellido: '',
  codigoCiudad: '11001',
  direccion: 'Calle 10 # 20-30',
  telefono: '3001234567',
};

describe('validarPersona', () => {
  it('acepta datos completos, con segundos nombres vacíos', () => {
    expect(validarPersona(PERSONA)).toEqual({});
  });

  it('exige todo menos los segundos nombres', () => {
    expect(Object.keys(validarPersona(PERSONA_VACIA)).sort()).toEqual([
      'codigoCiudad',
      'direccion',
      'numeroDocumento',
      'primerApellido',
      'primerNombre',
      'telefono',
      'tipoDocumento',
    ]);
  });

  it.each([
    ['CC', '1234', false],
    ['CC', '12345', true],
    ['CE', '12345', false],
    ['CE', '123456', true],
    ['NIT', '900123456', true],
    ['NIT', '900123456-7', true],
    ['NIT', '90012345-67', false],
    ['Pasaporte', 'AB123', true],
    ['Pasaporte', 'AB-123', false],
  ] as const)(
    'valida el número según el tipo: %s %s → %s',
    (tipoDocumento, numeroDocumento, ok) => {
      const errores = validarPersona({ ...PERSONA, tipoDocumento, numeroDocumento });
      expect(errores.numeroDocumento === undefined).toBe(ok);
    },
  );

  it.each([
    [{ primerNombre: 'Jos3' }, 'primerNombre'],
    [{ segundoApellido: 'Díaz!' }, 'segundoApellido'],
    [{ direccion: '# - #' }, 'direccion'],
    [{ direccion: 'Calle 10 @ 20' }, 'direccion'],
    [{ telefono: '300 1234' }, 'telefono'],
    [{ telefono: '123456' }, 'telefono'],
  ])('rechaza %o', (cambio, campo) => {
    expect(Object.keys(validarPersona({ ...PERSONA, ...cambio }))).toEqual([campo]);
  });
});

describe('validarPaquete', () => {
  const paquete = {
    largoM: '0,4',
    anchoM: '.3',
    altoM: '0.2',
    pesoKg: '4',
    valorDeclarado: '80000',
  };

  it('acepta coma o punto decimal', () => {
    expect(validarPaquete(paquete)).toEqual({});
    expect(aNumero('0,4')).toBe(0.4);
  });

  it('exige todos los campos', () => {
    expect(Object.keys(validarPaquete(PAQUETE_VACIO))).toHaveLength(5);
  });

  it.each([
    { largoM: '0' },
    { largoM: '.' },
    { largoM: '0,12345' },
    { pesoKg: '1,2345' },
    { pesoKg: '100000' },
    { valorDeclarado: '0' },
    { valorDeclarado: '100,5' },
  ])('rechaza %o', (cambio) => {
    expect(Object.keys(validarPaquete({ ...paquete, ...cambio }))).toEqual(Object.keys(cambio));
  });
});
