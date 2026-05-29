import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {

  email: string = '';
  password: string = '';

  loading: boolean = false;
  errorMessage: string = '';

  private apiUrl = 'https://localhost:7192/api/Login';

  constructor(private http: HttpClient) { }

  login(): void {
    this.errorMessage = '';

    if (!this.email || !this.password) {
      this.errorMessage = 'Ingresa tu correo y contraseña.';
      return;
    }

    const loginData = {
      email: this.email,
      password: this.password
    };

    this.loading = true;

    this.http.post<any>(this.apiUrl, loginData, {
      withCredentials: true
    }).subscribe({
      next: (response) => {
        this.loading = false;

        if (response.success) {
          console.log('Login correcto');

          // Redireccionar después del login
          window.location.href = '/home';
        }
      },
      error: (error) => {
        this.loading = false;

        if (error.status === 401) {
          this.errorMessage = 'Usuario o contraseña incorrectos.';
        } else {
          this.errorMessage = 'Ocurrió un error al iniciar sesión.';
        }

        console.error(error);
      }
    });
  }
}
