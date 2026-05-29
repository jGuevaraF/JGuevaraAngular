import { Component, OnInit } from '@angular/core';
import { UsuarioService, Usuario } from '../../services/usuario.service';

@Component({
  selector: 'app-getall',
  standalone: false,
  templateUrl: './getall.component.html',
  styleUrl: './getall.component.css'
})
export class GetallComponent implements OnInit {
  public usuarios: Usuario[] = [];

  constructor(private usuarioService: UsuarioService) { }

  ngOnInit(): void {
    this.getAll();
  }

  getAll(): void {
    this.usuarioService.getAll().subscribe({
      next: (usuarios) => this.usuarios = usuarios,
      error: (err) => console.error(err)
    });
  }

  delete(idUsuario: number): void {
    if (confirm('¿Seguro que quieres borrarlo?')) {
      this.usuarioService.delete(idUsuario).subscribe({
        next: () => this.getAll(),
        error: (err) => console.error(err)
      });
    }
  }
}
