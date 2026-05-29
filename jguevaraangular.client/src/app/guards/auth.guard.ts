import { Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, map, catchError, of } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class AuthGuard implements CanActivate {
  constructor(private http: HttpClient, private router: Router) { }

  canActivate(): Observable<boolean> {
    return this.http.post('https://localhost:7192/api/Login/VerifyAdminstrador', {}).pipe(
      map(() => true),
      catchError((error: HttpErrorResponse) => {
        if (error.status === 401) {
          this.router.navigate(['']);
        } else if (error.status === 403) {
          this.router.navigate(['/no-autorizado']);
        } else {
          this.router.navigate(['']);
        }

        return of(false);
      })
    );
  }
}
