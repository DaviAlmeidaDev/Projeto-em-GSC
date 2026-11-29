import { Component, computed, input, output, signal, OnInit, EventEmitter } from '@angular/core';
import { ReactiveFormsModule, FormControl, FormGroup } from '@angular/forms';
import { RouterLink } from '@angular/router';

import { CampoInput } from './models/campo-input';


@Component({
  imports: [ReactiveFormsModule, RouterLink],
  selector: 'app-registrar-dinamico-form',
  styleUrl: './registrar-dinamico-form.css',
  templateUrl: './registrar-dinamico-form.html',
})
export class RegistrarDinamicoForm<T> implements OnInit {
  campos = input<CampoInput[]>()
  nomeButton = input<string>()
  voltarButton = input<string>()
  objeto = input<T>()
  onSubmit = output<T>()

  idUsuario = localStorage.getItem('idUsuario')

  registrarDinamicoForm = new FormGroup({
  })
  ngOnInit(): void {
    this.campos()!.forEach(campo => {
      const valorObjeto = this.objeto() as Record<string, any> | undefined
      const valorCampo = valorObjeto ? valorObjeto[campo.nomeCampoReq] : null
      this.registrarDinamicoForm.addControl(campo.nomeCampoReq, new FormControl(valorCampo))
    })
  }

  submit() {
    this.onSubmit.emit(this.registrarDinamicoForm.value as T)
    
  }
}


