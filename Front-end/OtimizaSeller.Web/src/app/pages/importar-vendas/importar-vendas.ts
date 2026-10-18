import { Component, signal } from '@angular/core';

import { RegistrarDinamicoForm } from '../../../components/registrar-dinamico-form/registrar-dinamico-form';

@Component({
  imports: [RegistrarDinamicoForm],
  selector: 'app-importar-vendas',
  styleUrl: './importar-vendas.css',
  templateUrl: './importar-vendas.html',
})
export class ImportarVendas {
  quantidade = 3
labels = signal(<string[]>['Padrão,', 'dois', 'res'])
}
