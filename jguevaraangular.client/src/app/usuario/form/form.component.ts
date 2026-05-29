import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';

@Component({
  selector: 'app-form',
  standalone: false,
  templateUrl: './form.component.html',
  styleUrl: './form.component.css'
})
export class FormComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private fb = inject(FormBuilder);
  private http = inject(HttpClient);




  filteredSubcategories: any[] = [];

  isEditMode = false;
  form: FormGroup = this.fb.group({
    idUsuario: [0],
    userName: [''],
    nombre: ['',
      [Validators.required,
      Validators.minLength(4),
      Validators.pattern(/^[a-zA-Z]+$/)]],

    apellidoPaterno: ['',
      [Validators.required,
      Validators.pattern(/^[a-zA-Z]+$/)]],
    apellidoMaterno: [''],
    email: [''],
    password: [''],
    sexo: [''],
    telefono: [''],
    celular: [''],
    fechaNacimiento: [null],
    curp: [''],
    imagen: [''],
    status: [false],

    rol: this.fb.group({
      idRol: [0]
    }),

    direccion: this.fb.group({
      idDireccion: [0],
      calle: [''],
      numeroInterior: [''],
      numeroExterior: [''],

      colonia: this.fb.group({
        idColonia: [0],
        codigoPostal: [''],

        municipio: this.fb.group({
          idMunicipio: [0],

          estado: this.fb.group({
            idEstado: [0]
          })
        })
      })
    })
  });


  ngOnInit() {
    //idUsuario?
    const id = this.route.snapshot.paramMap.get('idUsuario');
    if (id) {
      this.isEditMode = true;
      // Petición usando subscribe
      this.http.get<any>(`http://localhost:5192/api/Usuario/GetById/${id}`)
        .subscribe({
          next: (data) => {
            this.form.patchValue(data.object); // Llena el formulario automáticamente
          },
          error: (err) => {
            console.error('Error al obtener el usuario:', err);
          }
        });


    }

    this.form.get('category')?.valueChanges.subscribe(categoryId => {

      console.log("Category:", categoryId);

      // limpiar subcategoría
      this.form.patchValue({ subcategory: null });

    });

  }


  Guardar() {
    console.log("enviado")
  }

}
