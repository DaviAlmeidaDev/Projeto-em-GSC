import { Component, OnInit, signal } from '@angular/core';

import { EstoqueService } from '../../../services/estoque/estoque.service';

import { DetailsProdutoRes } from '../../../models/responses/details-produto-res';
import { ToProdutoListMapper } from '../../../extensions/to-produto-list';
import { ListProuto } from '../../../models/mappers/list-produto';

import { TituloDinamico } from '../../../components/titulo-dinamico/titulo-dinamico';
import { ListarDinamico } from '../../../components/listar-dinamico/listar-dinamico';
import { RegistrarDinamicoButton } from '../../../components/registrar-dinamico-button/registrar-dinamico-button';

@Component({
  imports: [TituloDinamico, ListarDinamico, RegistrarDinamicoButton],
  selector: 'app-estoque',
  styleUrl: './estoque.css',
  templateUrl: './estoque.html',
})
export class Estoque implements OnInit {
  tabelaColunas = signal<string[]>(['ID', 'Produto', 'Quantidade Atual', 'Capacidade', 'Situação', 'Ativo?',])
  tabelaLinhas = signal<ListProuto[]>([])
  pageNumber = signal<number>(1)
  pageSize = signal<number>(0)
  pageCount = signal<number>(0)

  titulo = signal<string>('Estoque')
  descricao = signal<string>('Gerencie e acompanhe o estoque de seus produtos.')

  constructor(private service: EstoqueService) { }

  ngOnInit(): void {
    this.list(1, 1)
  }

  onPageChange(newPage: number): void {
    this.pageNumber.set(newPage)
    this.list(1, newPage)
  }

  list(idUsuario: number, pageNumber: number): void {
    this.service.list(idUsuario, pageNumber).subscribe(response => {
      const dados = response.dados
      const page = dados.page
      const mensagem = response.menssagem
      const status = response.status

      this.pageSize.set(dados.pageSize)
      this.pageCount.set(dados.pageCount)
      this.tabelaLinhas.set(page.map(d => ToProdutoListMapper.ToProdutoList(d)));
    })
  }


}
