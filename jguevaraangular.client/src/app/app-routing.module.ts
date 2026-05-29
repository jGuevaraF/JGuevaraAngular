import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { HomeComponent } from './home/home.component';
import { RandomUserComponent } from './random-user/random-user.component';
import { LoginComponent } from './login/login.component';
import { NoAutorizadoComponent } from './no-autorizado/no-autorizado.component'

const routes: Routes = [
  { path: 'home', component: HomeComponent },
  { path: 'random-user', component: RandomUserComponent },

  {
    path: 'usuario',
    loadChildren: () =>
      import('./usuario/usuario.module').then(m => m.UsuarioModule)
  },

  { path: 'no-autorizado', component: NoAutorizadoComponent },


  { path: '', component: LoginComponent }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
