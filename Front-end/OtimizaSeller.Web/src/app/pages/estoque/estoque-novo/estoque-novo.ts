import { Component, signal } from '@angular/core';

import { RegistrarDinamicoForm } from '../../../components/registrar-dinamico-form/registrar-dinamico-form';
import { CampoInput } from '../../../components/registrar-dinamico-form/models/campo-input';

@Component({
  imports: [RegistrarDinamicoForm],
  selector: 'app-estoque-novo',
  styleUrl: './estoque-novo.css',
  templateUrl: './estoque-novo.html',
})
export class EstoqueNovo {
  campos = signal<CampoInput[]>([
    { nomeCampo: 'Nome', placeholderCampo: 'Nome do produto', typeCampo: 'text' },
    { nomeCampo: 'Descrição', placeholderCampo: 'Expor de forma detalhada as características do produto', typeCampo: 'text' },
    { nomeCampo: 'Qtd. Atual', placeholderCampo: 'Saldo atual em estoque', typeCampo: 'number' },
    { nomeCampo: 'Qtd. Mínima', placeholderCampo: 'Alerta de estoque baixo', typeCampo: 'number' },
    { nomeCampo: 'Qtd. Máxima', placeholderCampo: 'Capacidade máxima que o estoque irá suportar', typeCampo: 'number' },
    { nomeCampo: 'CustoUnitario', placeholderCampo: 'Expor de forma detalhada as características do produto', typeCampo: 'number' }
  ])

}
