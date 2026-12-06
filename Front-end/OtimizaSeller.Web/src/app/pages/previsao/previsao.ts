import { Component, signal, OnInit } from '@angular/core';

import { ImportarVendasService } from '../../services/importar-vendas/importar-vendas.service';
import { EstoqueService } from '../../services/estoque/estoque.service';
import { PrevisaoCompletaRes } from '../../models/responses/previsao-completa';
import { Produto } from '../../models/responses/produto';

import { TituloDinamico } from '../../components/titulo-dinamico/titulo-dinamico';
import { Menu } from '../../components/menu/menu';

import { Dashboard } from '../../components/dashboard/dashboard';
import { SelecaoId } from '../../components/dashboard/models/selecaoid';

@Component({
  imports: [TituloDinamico, Menu, Dashboard],
  selector: 'app-previsao',
  styleUrl: './previsao.css',
  templateUrl: './previsao.html',
})
export class Previsao implements OnInit {
  log = signal<number>(1)

  titulo = signal<string>('Previsão');
  descricao = signal<string>(
    'Visualize previsões de vendas e estoque com base em dados históricos para apoiar suas decisões.'
  );

  dadosPrevisao = signal<PrevisaoCompletaRes>({
    dadosNormais: [],
    regressaoLinear: [],
  });

  selecaoProdutos = signal<SelecaoId[]>([]);

  constructor(
    private service: ImportarVendasService,
    private estoqueService: EstoqueService
  ) {}

  aoSelecionarProduto(idProduto: number): void {
    this.onSubmit(idProduto);
  }

 onSubmit(idProduto: number) {
  this.service.gerarPrevisaoProduto(idProduto).subscribe({
    next: (res) => {
      this.dadosPrevisao.set(res.dados);
    },
    error: (err) => {
      console.error(err.error?.menssagem);
    }
  })
}

  ngOnInit(): void {
    this.estoqueService.getAllProdutosByEstoque().subscribe({
      next: (res) => {
        const itensSelecao: SelecaoId[] = res.dados.map((item: Produto) => ({
          idSelecao: item.idProduto,
          nomeSelecao: item.nomeProduto,
        }));

        this.selecaoProdutos.set(itensSelecao);
      },
      error: (err) => {
        console.error(err.error?.menssagem);
      },
    });
  }
}