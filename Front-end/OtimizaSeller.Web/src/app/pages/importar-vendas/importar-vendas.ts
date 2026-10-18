import { Component, signal } from '@angular/core';

import { RegistrarDinamicoForm } from '../../components/registrar-dinamico-form/registrar-dinamico-form';
import { CampoInput } from '../../components/registrar-dinamico-form/models/campo-input';

@Component({
  imports: [RegistrarDinamicoForm],
  selector: 'app-importar-vendas',
  styleUrl: './importar-vendas.css',
  templateUrl: './importar-vendas.html',
})
export class ImportarVendas {
  camposInputs: CampoInput[] = [
    { nomeCampo: 'teste 1', typeCampo: 'text', placeholderCampo: 'teste 1...' },
    { nomeCampo: 'teste 2', typeCampo: 'number', placeholderCampo: 'teste 2...' }
  ]
}
