import { Component, OnInit, signal } from '@angular/core';

import { EstoqueService } from '../../../services/estoque/estoque.service';

import { DetailsProdutoRes } from '../../../models/responses/details-produto-res';
import { ToProdutoListMapper } from '../../../extensions/to-produto-list';
import { ListProuto } from '../../../models/mappers/list-produto';

import { TituloDinamico } from '../../../components/titulo-dinamico/titulo-dinamico';
import { ListarDinamico } from '../../../components/listar-dinamico/listar-dinamico';
import { Menu } from '../../../components/menu/menu';
import { ButtonMenssagem } from '../../../components/button-menssagem/button-menssagem';

@Component({
  imports: [TituloDinamico, ListarDinamico, Menu, ButtonMenssagem],
  selector: 'app-estoque',
  styleUrl: './estoque.css',
  templateUrl: './estoque.html',
})
export class Estoque implements OnInit {
  tabelaColunas = signal<string[]>(['ID', 'Produto', 'Quantidade Atual', 'Capacidade', 'Ativo?',])
  tabelaLinhas = signal<ListProuto[]>([])
  pageNumber = signal<number>(1)
  pageSize = signal<number>(0)
  pageCount = signal<number>(0)

  titulo = signal<string>('Estoque')
  descricao = signal<string>('Visualize e gerencie seus produtos em estoque.')

  mensagem = signal<string | null>(null)
  status = signal<boolean>(true)

  constructor(private service: EstoqueService) { }

  ngOnInit() {
    
    this.onList(1)
  }

  onList(pageNumber: number) {
    this.service.list(pageNumber).subscribe(response => {
      const dados = response.dados
      const page = dados.page
      const mensagem = response.menssagem
      const status = response.status



      this.pageSize.set(dados.pageSize)
      this.pageCount.set(dados.pageCount)
      this.tabelaLinhas.set(page.map(d => ToProdutoListMapper.ToProdutoList(d)))

      if(this.tabelaLinhas != null){
      this.mensagem.set(mensagem)

      }
      this.status.set(status)
    })
  }

  onPageChange(newPage: number) {
    this.pageNumber.set(newPage)
    this.onList(newPage)
  }

  onRemove(produto: ListProuto) {
    const idProduto = produto.idProduto

    this.service.remover(idProduto).subscribe({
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
