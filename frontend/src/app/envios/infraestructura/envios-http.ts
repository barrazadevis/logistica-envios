import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { API_URL } from '../../compartido/api-url';
import { Envio, Factura, Pagina } from '../dominio/envio';
import { aNumero, DatosPaquete } from '../dominio/paquete';
import { DatosPersona } from '../dominio/persona';
import { EnviosRepositorio } from '../dominio/repositorios';

@Injectable()
export class EnviosHttp extends EnviosRepositorio {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_URL)}/envios`;

  registrar(remitente: DatosPersona, destinatario: DatosPersona, paquete: DatosPaquete) {
    return firstValueFrom(
      this.http.post<Envio>(this.url, {
        remitente: aSolicitud(remitente),
        destinatario: aSolicitud(destinatario),
        paquete: {
          largoM: aNumero(paquete.largoM),
          anchoM: aNumero(paquete.anchoM),
          altoM: aNumero(paquete.altoM),
          pesoKg: aNumero(paquete.pesoKg),
          valorDeclarado: aNumero(paquete.valorDeclarado),
        },
      }),
    );
  }

  obtener(numeroRemesa: string) {
    return firstValueFrom(this.http.get<Envio>(this.ruta(numeroRemesa)));
  }

  obtenerFactura(numeroRemesa: string) {
    return firstValueFrom(this.http.get<Factura>(`${this.ruta(numeroRemesa)}/factura`));
  }

  listar(pagina: number) {
    return firstValueFrom(
      this.http.get<Pagina<Envio>>(this.url, { params: { pagina, tamano: 20 } }),
    );
  }

  private ruta(numeroRemesa: string): string {
    return `${this.url}/${encodeURIComponent(numeroRemesa)}`;
  }
}

/** Los nombres opcionales vacíos viajan como null. */
function aSolicitud(persona: DatosPersona) {
  return Object.fromEntries(
    Object.entries(persona).map(([campo, valor]) => [campo, valor.trim() || null]),
  );
}
