import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { HEADERComponent } from './header/header.component';
import { FooterComponent } from './footer/footer.component';

import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { HomeComponent } from './home/home.component';
import { RandomUserComponent } from './random-user/random-user.component';
import { LoginComponent } from './login/login.component'


import { AuthInterceptor } from './interceptors/auth.interceptor';
import { NoAutorizadoComponent } from './no-autorizado/no-autorizado.component';


@NgModule({
  declarations: [
    AppComponent,
    HEADERComponent,
    FooterComponent,
    HomeComponent,
    RandomUserComponent,
    LoginComponent,
    NoAutorizadoComponent
  ],
  imports: [
    BrowserModule, HttpClientModule,
    AppRoutingModule, FormsModule, ReactiveFormsModule
  ],
  providers: [
    {
      provide: HTTP_INTERCEPTORS,
      useClass: AuthInterceptor,
      multi: true
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
