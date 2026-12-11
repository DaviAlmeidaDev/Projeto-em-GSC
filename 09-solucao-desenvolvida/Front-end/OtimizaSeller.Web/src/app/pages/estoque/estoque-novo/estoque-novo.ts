import { Component, signal } from '@angular/core';
import { Router } from '@angular/router';


import { EstoqueService } from '../../../services/estoque/estoque.service';

import { RegisterProdutoReq } from '../../../models/requests/register-produto-req';

import { RegistrarDinamicoForm } from '../../../components/registrar-dinamico-form/registrar-dinamico-form';
import { CampoInput } from '../../../components/registrar-dinamico-form/models/campo-input';

import { TituloDinamico } from '../../../components/titulo-dinamico/titulo-dinamico';
import { ButtonMenssagem } from '../../../components/button-menssagem/button-menssagem';

@Component({
  imports: [RegistrarDinamicoForm, TituloDinamico, ButtonMenssagem],
  selector: 'app-estoque-novo',
  styleUrl: './estoque-novo.css',
  templateUrl: './estoque-novo.html',
})
export class EstoqueNovo {
  titulo = signal<string>('Registrar estoque')
  descricao = signal<string>('Registre um estoque preenchendo os campos com as informações solicitadas.')

  mensagem = signal<string | null>(null)
  status = signal<boolean>(true)

  campos = signal<CampoInput[]>([
    { nomeCampoReq: 'nomeProduto', nomeCampoExibir: 'Nome', placeholderCampo: 'Informe o nome do produto...', typeCampo: 'text' },
    { nomeCampoReq: 'descricaoProduto', nomeCampoExibir: 'Descrição', placeholderCampo: 'Descreva as principais características do produto...', typeCampo: 'text' },
    { nomeCampoReq: 'quantidadeAtual', nomeCampoExibir: 'Qtd. Atual', placeholderCampo: 'Digite a quantidade disponível em estoque...', typeCampo: 'number' },
    { nomeCampoReq: 'quantidadeMinima', nomeCampoExibir: 'Qtd. Mínima', placeholderCampo: 'Defina o limite mínimo para alerta de reposição...', typeCampo: 'number' },
    { nomeCampoReq: 'quantidadeMaxima', nomeCampoExibir: 'Qtd. Máxima', placeholderCampo: 'Digite a capacidade máxima de armazenamento...', typeCampo: 'number' },
    { nomeCampoReq: 'custoUnitario', nomeCampoExibir: 'CustoUnitario', placeholderCampo: 'Digite o custo de aquisição ou produção por unidade...', typeCampo: 'number' }
  ])
  nomeButton = signal<string>('Enviar')
  voltarButton = signal<string>('/estoque')

  constructor(private service: EstoqueService, private router: Router) { }

  onSubmit(dto: RegisterProdutoReq) {
    this.service.register(dto).subscribe({
      next: (res) => {
        const dados = res.dados
        const mensagem = res.menssagem
        const status = res.status

        this.mensagem.set(mensagem)
        this.status.set(status)
        this.router.navigate(['/estoque'])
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
