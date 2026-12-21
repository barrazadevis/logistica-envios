import { DatosPaquete } from './paquete';
import { DatosPersona } from './persona';
import { Ciudad, Envio, Factura, Pagina } from './envio';
import { Tarifario } from './tarifario';

// Clases abstractas y no interfaces: sirven a la vez de contrato y de token de inyección.

export abstract class EnviosRepositorio {
  abstract registrar(
    remitente: DatosPersona,
    destinatario: DatosPersona,
    paquete: DatosPaquete,
  ): Promise<Envio>;
  abstract obtener(numeroRemesa: string): Promise<Envio>;
  abstract obtenerFactura(numeroRemesa: string): Promise<Factura>;
  abstract listar(pagina: number): Promise<Pagina<Envio>>;
}

export abstract class ConfiguracionRepositorio {
  abstract tarifario(): Promise<Tarifario>;
  abstract ciudades(): Promise<readonly Ciudad[]>;
}
