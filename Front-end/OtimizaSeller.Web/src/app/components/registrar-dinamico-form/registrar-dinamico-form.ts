import { Component, computed, input, signal } from '@angular/core';

import { CampoInput } from './models/campo-input';

@Component({
  imports: [],
  selector: 'app-registrar-dinamico-form',
  styleUrl: './registrar-dinamico-form.css',
  templateUrl: './registrar-dinamico-form.html',
})
export class RegistrarDinamicoForm {
  camposInputs = input<CampoInput[]>()

}


