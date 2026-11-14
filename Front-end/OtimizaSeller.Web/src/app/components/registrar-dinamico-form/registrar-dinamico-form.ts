import { Component, computed, input, output, signal, OnInit, EventEmitter } from '@angular/core';
import { ReactiveFormsModule, FormControl, FormGroup } from '@angular/forms';

import { CampoInput } from './models/campo-input';


@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-registrar-dinamico-form',
  styleUrl: './registrar-dinamico-form.css',
  templateUrl: './registrar-dinamico-form.html',
})
export class RegistrarDinamicoForm<T> implements OnInit {
  campos = input<CampoInput[]>()
  onSubmit = output<T>()

  registrarDinamicoForm = new FormGroup({
  })

  ngOnInit(): void {
    this.campos()!.forEach(campo => {
      this.registrarDinamicoForm.addControl(campo.nomeCampoReq, new FormControl(''))
    })
    this.registrarDinamicoForm.addControl('idUsuario', new FormControl(1))
  }

  submit() {
    this.onSubmit.emit(this.registrarDinamicoForm.value as T)
  }
}


