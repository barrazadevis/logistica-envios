import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { API_URL } from '../compartido/api-url';
import { AvisosStore } from '../compartido/avisos/avisos.store';
import { ErrorApi } from '../compartido/errores/error-api';
import { erroresInterceptor } from '../compartido/errores/errores.interceptor';
import { conSesionGuard, sinSesionGuard } from './aplicacion/sesion.guard';
import { SesionStore } from './aplicacion/sesion.store';
import { AlmacenSesion, Autenticador } from './dominio/puertos';
import { Sesion } from './dominio/sesion';
import { AlmacenSesionNavegador } from './infraestructura/almacen-sesion-navegador';
import { AutenticacionHttp } from './infraestructura/autenticacion-http';
import { autenticacionInterceptor } from './infraestructura/autenticacion.interceptor';

@Component({ template: '' })
class Vacio {}

const CLAVE = 'logistica.sesion';
const sesion = (duracionMs: number, token = 'token-1'): Sesion => ({
  token,
  expiraEn: new Date(Date.now() + duracionMs).toISOString(),
  usuario: { nombreUsuario: 'operador', nombreCompleto: 'Operador', rol: 'Operador' },
});

describe('Autenticación', () => {
  let http: HttpTestingController;
  let router: Router;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([
          { path: 'login', component: Vacio, canActivate: [sinSesionGuard] },
          { path: '', pathMatch: 'full', component: Vacio, canActivate: [conSesionGuard] },
          { path: 'reporte', component: Vacio, canActivate: [conSesionGuard] },
        ]),
        provideHttpClient(withInterceptors([erroresInterceptor, autenticacionInterceptor])),
        provideHttpClientTesting(),
        { provide: API_URL, useValue: 'http://api.test/api' },
        { provide: Autenticador, useClass: AutenticacionHttp },
        { provide: AlmacenSesion, useClass: AlmacenSesionNavegador },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    router = TestBed.inject(Router);
  });

  afterEach(() => {
    http.verify();
    vi.useRealTimers();
  });

  const conSesionGuardada = (valor = sesion(60_000)) =>
    sessionStorage.setItem(CLAVE, JSON.stringify(valor));
  const pedir = (url: string) =>
    firstValueFrom(TestBed.inject(HttpClient).get(url)).catch((error: unknown) => error);
  const noAutorizado = { status: 401, statusText: 'Unauthorized' };

  it('sin sesión, el guard lleva al login y recuerda el destino', async () => {
    await router.navigateByUrl('/reporte');
    expect(router.url).toBe('/login?volver=%2Freporte');
  });

  it('con sesión vigente entra, y el login redirige al inicio', async () => {
    conSesionGuardada();
    await router.navigateByUrl('/reporte');
    expect(router.url).toBe('/reporte');
    await router.navigateByUrl('/login');
    expect(router.url).toBe('/');
  });

  it.each([
    ['vencida', JSON.stringify(sesion(-1))],
    ['corrupta', '{no es json'],
  ])('descarta una sesión guardada %s', async (_, guardada) => {
    sessionStorage.setItem(CLAVE, guardada);
    await router.navigateByUrl('/reporte');
    expect(router.url).toContain('/login');
  });

  it('guarda la sesión al iniciar y la borra al salir', async () => {
    const store = TestBed.inject(SesionStore);
    const inicio = store.iniciar('operador', 'clave');
    const peticion = http.expectOne('http://api.test/api/auth/login');
    expect(peticion.request.headers.has('Authorization')).toBe(false);
    peticion.flush(sesion(60_000));
    await inicio;

    TestBed.tick();
    expect(sessionStorage.getItem(CLAVE)).toContain('token-1');
    store.cerrar();
    TestBed.tick();
    expect(sessionStorage.getItem(CLAVE)).toBeNull();
  });

  it('adjunta el token a la API y nunca a otro dominio', () => {
    conSesionGuardada();
    void pedir('http://api.test/api/envios');
    void pedir('http://otro.test/api/envios');

    const propia = http.expectOne('http://api.test/api/envios');
    const ajena = http.expectOne('http://otro.test/api/envios');
    expect(propia.request.headers.get('Authorization')).toBe('Bearer token-1');
    expect(ajena.request.headers.has('Authorization')).toBe(false);
    propia.flush({});
    ajena.flush({});
  });

  it('un 401 cierra la sesión y lleva al login con el destino', async () => {
    conSesionGuardada();
    await router.navigateByUrl('/reporte');
    const respuesta = pedir('http://api.test/api/envios');
    http.expectOne('http://api.test/api/envios').flush(null, noAutorizado);
    await respuesta;

    expect(TestBed.inject(SesionStore).token()).toBeNull();
    await vi.waitFor(() => expect(router.url).toBe('/login?motivo=expirada&volver=%2Freporte'));
  });

  it('una clave errónea muestra el motivo sin tratarse como sesión vencida', async () => {
    const inicio = TestBed.inject(SesionStore).iniciar('operador', 'mala');
    http
      .expectOne('http://api.test/api/auth/login')
      .flush({ detail: 'Usuario o contraseña incorrectos.' }, noAutorizado);
    await expect(inicio).rejects.toThrow('Usuario o contraseña incorrectos.');
    expect(router.url).toBe('/');
  });

  it('cierra la sesión sola cuando el token vence', () => {
    vi.useFakeTimers();
    conSesionGuardada(sesion(60_000));
    const store = TestBed.inject(SesionStore);
    TestBed.tick();

    vi.advanceTimersByTime(59_000);
    expect(store.token()).toBe('token-1');
    vi.advanceTimersByTime(1_000);
    expect(store.token()).toBeNull();
  });

  it('traduce los errores por campo y solo avisa de los que ninguna vista resuelve', async () => {
    const avisos = TestBed.inject(AvisosStore);

    const invalida = pedir('http://api.test/api/envios');
    http
      .expectOne('http://api.test/api/envios')
      .flush(
        { errors: { 'remitente.telefono': ['Muy corto.'] } },
        { status: 400, statusText: 'Bad Request' },
      );
    expect((await invalida) as ErrorApi).toMatchObject({
      estado: 400,
      campos: { 'remitente.telefono': 'Muy corto.' },
    });
    expect(avisos.actual()).toBeNull();

    const caida = pedir('http://api.test/api/envios');
    http.expectOne('http://api.test/api/envios').error(new ProgressEvent('error'));
    expect((await caida) as ErrorApi).toMatchObject({ estado: 0 });
    expect(avisos.actual()?.mensaje).toContain('No hay conexión');
  });
});
