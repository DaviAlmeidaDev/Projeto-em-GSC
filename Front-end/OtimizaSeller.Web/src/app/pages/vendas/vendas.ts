import { Component, signal } from '@angular/core';

import { ImportarVendasService } from '../../services/importar-vendas/importar-vendas.service';

import { ListVenda } from '../../models/mappers/list-venda';
import { ToProdutoListMapper } from '../../extensions/to-produto-list';

import { TituloDinamico } from '../../components/titulo-dinamico/titulo-dinamico';
import { Menu } from '../../components/menu/menu';
import { ListarDinamico } from '../../components/listar-dinamico/listar-dinamico';

@Component({
  imports: [TituloDinamico, Menu,ListarDinamico],
  selector: 'app-vendas',
  styleUrl: './vendas.css',
  templateUrl: './vendas.html',
})
export class Vendas {
  log = signal<number>(1)
  trace = signal<number>(1)
  
  tabelaColunas = signal<string[]>(['ID Lote', 'Produto', 'Quantidade Vendida', 'Preço Unitário', 'Total',])
  tabelaLinhas = signal<ListVenda[]>([])
  pageNumber = signal<number>(1)
  pageSize = signal<number>(0)
  pageCount = signal<number>(0)

  titulo = signal<string>('Vendas')
  descricao = signal<string>('Visualize e gerencie seus produtos em estoque.')

  constructor(private service: ImportarVendasService) { }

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
      this.tabelaLinhas.set(page.map(d => ToProdutoListMapper.ToVendaList(d)))

    })
  }

  onPageChange(newPage: number) {
    this.pageNumber.set(newPage)
    this.onList(newPage)
  }

}
