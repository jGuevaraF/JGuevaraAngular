import { Injectable } from '@angular/core';
import { HttpInterceptor, HttpRequest, HttpHandler, HttpEvent } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {

  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> { //cacha todas las peticiones
    const authReq = req.clone({ //se clona, para poder ingresar el token
      withCredentials: true //envia el token automaticamente
    });
    return next.handle(authReq); //hace la peticion al servidor
  }
}
