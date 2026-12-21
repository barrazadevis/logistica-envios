import { TestBed } from '@angular/core/testing';
import { AvisosStore } from '../../compartido/avisos/avisos.store';
import { ErrorApi } from '../../compartido/errores/error-api';
import { CampoPaquete } from '../dominio/paquete';
import { CampoPersona, DatosPersona } from '../dominio/persona';
import { ConfiguracionRepositorio, EnviosRepositorio } from '../dominio/repositorios';
import { Tarifario } from '../dominio/tarifario';
import { RegistroEnvioStore } from './registro-envio.store';

const TARIFARIO: Tarifario = {
  tarifaBase: 45_000,
  pesoBaseKg: 5,
  valorKgAdicional: 2_000,
  topeValorDeclarado: 1_500_000,
  limiteVolumenM3: 1.2,
  porcentajeIva: 19,
  rangos: [
    { hasta: 100_000, porcentaje: 1 },
    { hasta: 1_500_000, porcentaje: 4 },
  ],
};
const PERSONA: DatosPersona = {
  tipoDocumento: 'CC',
  numeroDocumento: '1020304050',
  primerNombre: 'José',
  segundoNombre: '',
  primerApellido: 'Peña',
  segundoApellido: '',
  codigoCiudad: '11001',
  direccion: 'Calle 10 # 20-30',
  telefono: '3001234567',
};
const PAQUETE = {
  largoM: '0,4',
  anchoM: '0,3',
  altoM: '0,2',
  pesoKg: '4',
  valorDeclarado: '80000',
};

describe('RegistroEnvioStore', () => {
  const envios = { registrar: vi.fn() };
  const configuracion = { tarifario: vi.fn(), ciudades: vi.fn() };
  let store: RegistroEnvioStore;

  beforeEach(async () => {
    vi.resetAllMocks();
    configuracion.tarifario.mockResolvedValue(TARIFARIO);
    configuracion.ciudades.mockResolvedValue([{ codigo: '11001', nombre: 'Bogotá, D.C.' }]);
    TestBed.configureTestingModule({
      providers: [
        RegistroEnvioStore,
        { provide: EnviosRepositorio, useValue: envios },
        { provide: ConfiguracionRepositorio, useValue: configuracion },
      ],
    });
    store = TestBed.inject(RegistroEnvioStore);
    await cargar();
  });

  async function cargar() {
    TestBed.tick();
    await vi.waitFor(() => expect(store.tarifario.isLoading()).toBe(false));
  }

  function llenar(cambios: Partial<typeof PAQUETE> = {}) {
    for (const [campo, valor] of Object.entries(PERSONA)) {
      store.cambiarPersona('remitente', campo as CampoPersona, valor);
      store.cambiarPersona('destinatario', campo as CampoPersona, valor);
    }
    for (const [campo, valor] of Object.entries({ ...PAQUETE, ...cambios }))
      store.cambiarPaquete(campo as CampoPaquete, valor);
  }

  it('recalcula mientras se escribe', () => {
    store.cambiarPaquete('pesoKg', '4');
    expect(store.valorBruto()).toBe(45_000);
    expect(store.liquidacion()).toBeNull();

    store.cambiarPaquete('valorDeclarado', '80000');
    expect(store.liquidacion()?.total).toBe(54_085.5);

    store.cambiarPaquete('pesoKg', '6');
    expect(store.valorBruto()).toBe(47_000);
  });

  it('toma los límites de los medidores del tarifario vigente', () => {
    store.cambiarPaquete('valorDeclarado', '80000');
    expect(store.valorDeclarado()).toBe(80_000);
    expect(store.limites()).toEqual({ volumenM3: 1.2, valorDeclarado: 1_500_000 });
  });

  it('rehace el cálculo cuando cambian las tarifas, sin perder lo escrito', async () => {
    llenar();
    configuracion.tarifario.mockResolvedValue({ ...TARIFARIO, tarifaBase: 50_000 });
    store.actualizarTarifario();
    await cargar();
    expect(store.valorBruto()).toBe(50_000);
    expect(store.personas.remitente()).toEqual(PERSONA);
  });

  it.each([{ valorDeclarado: '1500001' }, { largoM: '1,5', anchoM: '1', altoM: '0,9' }])(
    'bloquea la venta con %o',
    async (cambios) => {
      llenar(cambios);
      expect(store.bloqueos()).toHaveLength(1);
      expect(store.puedeIntentar()).toBe(false);
      expect(await store.registrar()).toBeNull();
      expect(envios.registrar).not.toHaveBeenCalled();
    },
  );

  it('muestra los errores al salir del campo y todos al intentar registrar', async () => {
    expect(store.errores()).toEqual({});
    store.visitar('remitente.telefono');
    expect(Object.keys(store.errores())).toEqual(['remitente.telefono']);

    await store.registrar();
    expect(Object.keys(store.errores())).toHaveLength(19);
    expect(envios.registrar).not.toHaveBeenCalled();
  });

  it('no registra dos ventas si se pulsa dos veces', async () => {
    llenar();
    const venta = { numeroRemesa: 1000001, liquidacion: { total: 54_085.5 } };
    envios.registrar.mockResolvedValue(venta);

    const resultados = await Promise.all([store.registrar(), store.registrar()]);
    expect(resultados).toEqual([venta, null]);
    expect(envios.registrar).toHaveBeenCalledTimes(1);
    expect(TestBed.inject(AvisosStore).actual()).toBeNull();
  });

  it('avisa si el total cobrado no es el que se informó', async () => {
    llenar();
    envios.registrar.mockResolvedValue({ liquidacion: { total: 60_095 } });
    await store.registrar();
    expect(TestBed.inject(AvisosStore).actual()?.mensaje).toMatch(/60\.095,00 y no .*54\.085,50/);
  });

  it('ubica los errores del servidor en su campo y los retira al corregirlo', async () => {
    llenar();
    envios.registrar.mockRejectedValue(
      new ErrorApi(400, 'Datos inválidos', { 'remitente.telefono': 'No existe.' }),
    );
    await store.registrar();
    expect(store.errores()).toEqual({ 'remitente.telefono': 'No existe.' });

    store.cambiarPersona('remitente', 'telefono', '3007654321');
    expect(store.errores()).toEqual({});
  });

  it('ante un rechazo de negocio muestra el motivo y vuelve a pedir las tarifas', async () => {
    llenar();
    envios.registrar.mockRejectedValue(new ErrorApi(422, 'Supera el tope.'));
    await store.registrar();
    await cargar();
    expect(store.rechazo()).toBe('Supera el tope.');
    expect(configuracion.tarifario).toHaveBeenCalledTimes(2);
  });

  it('si se pierde la conexión pide revisar el reporte antes de repetir', async () => {
    llenar();
    envios.registrar.mockRejectedValue(new ErrorApi(0, 'Sin conexión'));
    await store.registrar();
    expect(store.rechazo()).toContain('revise en el reporte');
  });
});
