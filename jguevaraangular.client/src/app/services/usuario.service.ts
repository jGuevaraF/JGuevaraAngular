import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

export interface Usuario {
  idUsuario: number;
  nombre: string;
  apellidoPaterno: string;
  apellidoMaterno: string;
}

@Injectable({ providedIn: 'root' })
export class UsuarioService {
  private apiUrl = 'https://localhost:7192/api/Usuario';
  private authUrl = 'https://localhost:7192/api/Login/VerifyAdminstrador';

  constructor(private http: HttpClient) { }

  verificarRol(): Observable<any> {
    return this.http.post(this.authUrl, {});
  }

  getAll(): Observable<Usuario[]> {
    return this.http.get<any>(this.apiUrl).pipe(
      map(res => res.objects)
    );
  }

  delete(idUsuario: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${idUsuario}`);
  }
}
