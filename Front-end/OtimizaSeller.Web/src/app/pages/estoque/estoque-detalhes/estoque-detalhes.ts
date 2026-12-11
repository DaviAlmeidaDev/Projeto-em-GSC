import { Component, signal, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

import { EstoqueService } from '../../../services/estoque/estoque.service';

import { UpdateDetailsProdutoReq } from '../../../models/requests/update-details-produto-req';
import { DetailsProdutoRes } from '../../../models/responses/details-produto-res';

import { RegistrarDinamicoForm } from '../../../components/registrar-dinamico-form/registrar-dinamico-form';
import { CampoInput } from '../../../components/registrar-dinamico-form/models/campo-input';

import { TituloDinamico } from '../../../components/titulo-dinamico/titulo-dinamico';
import { ButtonMenssagem } from '../../../components/button-menssagem/button-menssagem';


@Component({
  imports: [RegistrarDinamicoForm, TituloDinamico, ButtonMenssagem],
  selector: 'app-estoque-detalhes',
  styleUrl: './estoque-detalhes.css',
  templateUrl: './estoque-detalhes.html',
})
export class EstoqueDetalhes implements OnInit {
  produto = signal<DetailsProdutoRes | undefined>(undefined)
  idProduto: number = 0

  titulo = signal<string>('Detalhes do estoque')
  descricao = signal<string>('Gerencie e acompanhe seus produtos em estoque.')

  mensagem = signal<string | null>(null)
  status = signal<boolean>(true)

  campos = signal<CampoInput[]>([
    { nomeCampoReq: 'idProduto', nomeCampoExibir: 'ID', placeholderCampo: 'Nome do produto', typeCampo: 'text' },

    { nomeCampoReq: 'nomeProduto', nomeCampoExibir: 'Nome', placeholderCampo: 'Nome do produto', typeCampo: 'text' },
    { nomeCampoReq: 'descricaoProduto', nomeCampoExibir: 'Descrição', placeholderCampo: 'Expor de forma detalhada as características do produto', typeCampo: 'text' },
    { nomeCampoReq: 'quantidadeAtual', nomeCampoExibir: 'Qtd. Atual', placeholderCampo: 'Saldo atual em estoque', typeCampo: 'number' },
    { nomeCampoReq: 'quantidadeMinima', nomeCampoExibir: 'Qtd. Mínima', placeholderCampo: 'Alerta de estoque baixo', typeCampo: 'number' },
    { nomeCampoReq: 'quantidadeMaxima', nomeCampoExibir: 'Qtd. Máxima', placeholderCampo: 'Capacidade máxima que o estoque irá suportar', typeCampo: 'number' },
    { nomeCampoReq: 'custoUnitario', nomeCampoExibir: 'CustoUnitario', placeholderCampo: 'Expor de forma detalhada as características do produto', typeCampo: 'number' },
    { nomeCampoReq: 'ativo', nomeCampoExibir: 'Ativo?', placeholderCampo: 'Este produto está ativo?', typeCampo: 'boolean' }

  ])

  nomeButton = signal<string>('Enviar')
  voltarButton = signal<string>('/estoque')
  constructor(private service: EstoqueService, private route: ActivatedRoute) { }

  ngOnInit() {
    this.idProduto = Number(this.route.snapshot.paramMap.get('idProduto'))

    this.service.getProdutoDetails(this.idProduto).subscribe({
      next: (res) => {
        const dados = res.dados
        const mensagem = res.menssagem
        const status = res.status

        this.produto.set(dados)

        this.mensagem.set(mensagem)
        this.status.set(status)

      },

      error: (err) => {
        const dados = err.error.dados
        const mensagem = err.error.menssagem
        const status = err.error.status

        this.mensagem.set(mensagem)
        this.status.set(status)

      }
    })
  }

  onSubmit(dto: DetailsProdutoRes) {
    dto.idProduto = this.idProduto

    this.service.update(dto).subscribe({
      next: (res) => {
        const dados = res.dados
        const mensagem = res.menssagem
        const status = res.status

        this.mensagem.set(mensagem)
        this.status.set(status)
      },

      error: (err) => {
        const dados = err.error.dados
        const mensagem = err.error.menssagem
        const status = err.error.status

        this.mensagem.set(mensagem)
        this.status.set(status)
      }
    })
  }
}
