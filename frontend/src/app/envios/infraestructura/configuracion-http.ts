import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { API_URL } from '../../compartido/api-url';
import { Ciudad } from '../dominio/envio';
import { ConfiguracionRepositorio } from '../dominio/repositorios';
import { Tarifario } from '../dominio/tarifario';

@Injectable()
export class ConfiguracionHttp extends ConfiguracionRepositorio {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_URL)}/configuracion`;

  tarifario() {
    return firstValueFrom(this.http.get<Tarifario>(`${this.url}/tarifario`));
  }

  ciudades() {
    return firstValueFrom(this.http.get<Ciudad[]>(`${this.url}/ciudades`));
  }
}
