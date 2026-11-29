import { Component, signal } from '@angular/core';

import { EstoqueService } from '../../../services/estoque/estoque.service';

import { RegisterProdutoReq } from '../../../models/requests/register-produto-req';

import { RegistrarDinamicoForm } from '../../../components/registrar-dinamico-form/registrar-dinamico-form';
import { CampoInput } from '../../../components/registrar-dinamico-form/models/campo-input';

import { TituloDinamico } from '../../../components/titulo-dinamico/titulo-dinamico';

@Component({
  imports: [RegistrarDinamicoForm, TituloDinamico],
  selector: 'app-estoque-novo',
  styleUrl: './estoque-novo.css',
  templateUrl: './estoque-novo.html',
})
export class EstoqueNovo {
  titulo = signal<string>('Estoque')
  descricao = signal<string>('Gerencie e acompanhe o estoque de seus produtos.')

  campos = signal<CampoInput[]>([
    { nomeCampoReq: 'nomeProduto', nomeCampoExibir: 'Nome', placeholderCampo: 'Nome do produto', typeCampo: 'text' },
    { nomeCampoReq: 'descricaoProduto', nomeCampoExibir: 'Descrição', placeholderCampo: 'Expor de forma detalhada as características do produto', typeCampo: 'text' },
    { nomeCampoReq: 'quantidadeAtual', nomeCampoExibir: 'Qtd. Atual', placeholderCampo: 'Saldo atual em estoque', typeCampo: 'number' },
    { nomeCampoReq: 'quantidadeMinima', nomeCampoExibir: 'Qtd. Mínima', placeholderCampo: 'Alerta de estoque baixo', typeCampo: 'number' },
    { nomeCampoReq: 'quantidadeMaxima', nomeCampoExibir: 'Qtd. Máxima', placeholderCampo: 'Capacidade máxima que o estoque irá suportar', typeCampo: 'number' },
    { nomeCampoReq: 'custoUnitario', nomeCampoExibir: 'CustoUnitario', placeholderCampo: 'Expor de forma detalhada as características do produto', typeCampo: 'number' }
  ])
  nomeButton = signal<string>('Enviar')
  voltarButton = signal<string>('/estoque')

  constructor(private service: EstoqueService) { }

  onSubmit(dto: RegisterProdutoReq) {
    this.service.register(dto).subscribe({
      next: (res) => {
        const dados = res.dados
        const mesagem = res.menssagem
        const status = res.status

        console.log(dados)
        console.log(mesagem)
        console.log(status)
      },

      error: (err) => {
        const dados = err.error.dados
        const mesagem = err.error.menssagem
        const status = err.error.status

        console.log(dados)
        console.log(mesagem)
        console.log(status)
      }
    })
  }
}
