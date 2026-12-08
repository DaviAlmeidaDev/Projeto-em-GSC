import { Component, signal } from '@angular/core';

import { ImportarVendasService } from '../../services/importar-vendas/importar-vendas.service';

import { ListVenda } from '../../models/mappers/list-venda';

@Component({
  imports: [],
  selector: 'app-vendas',
  styleUrl: './vendas.css',
  templateUrl: './vendas.html',
})
export class Vendas {

  tabelaColunas = signal<string[]>(['ID Lote', 'Produto', 'Quantidade Vendida', 'Preço Unitário', 'Total',])
  tabelaLinhas = signal<ListVenda[]>([])
  pageNumber = signal<number>(1)
  pageSize = signal<number>(0)
  pageCount = signal<number>(0)

  titulo = signal<string>('Vendas')
  descricao = signal<string>('Visualize e gerencie seus produtos em estoque.')

  constructor(private service: ImportarVendasService) { }
}
