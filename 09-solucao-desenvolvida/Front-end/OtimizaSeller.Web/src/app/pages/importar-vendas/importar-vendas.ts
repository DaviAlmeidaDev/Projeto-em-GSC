import { Component, OnInit, signal } from '@angular/core';
import { LucideCloudUpload } from '@lucide/angular';

import { ImportarVendasService } from '../../services/importar-vendas/importar-vendas.service'
import { DetailsHistoricoVendasLoteRes } from '../../models/responses/details-historico-vendas-lote-res';

import { TituloDinamico } from '../../components/titulo-dinamico/titulo-dinamico';
import { CardMedio } from './components/card-medio/card-medio';
import { ListarDinamico } from '../../components/listar-dinamico/listar-dinamico';
import { Menu } from '../../components/menu/menu';
import { ButtonMenssagem } from '../../components/button-menssagem/button-menssagem';


@Component({
  imports: [LucideCloudUpload, CardMedio, ListarDinamico, TituloDinamico, Menu, ButtonMenssagem],
  selector: 'app-importar-vendas',
  styleUrl: './importar-vendas.css',
  templateUrl: './importar-vendas.html',
})
export class ImportarVendas implements OnInit {
  tabelaColunas = signal<string[]>(['ID', 'Data de Importação'])
  tabelaLinhas = signal<DetailsHistoricoVendasLoteRes[]>([])
  pageNumber = signal<number>(1)
  pageSize = signal<number>(0)
  pageCount = signal<number>(0)

  titulo = signal<string>('Importar Vendas')
  descricao = signal<string>('Envie sua planilha com os registros diários de vendas.')

  log = signal<number>(1)
  constructor(private service: ImportarVendasService) { }

  tituloCardHistoricos = signal<string>("Histórico de importações")
  tituloCardEx = signal<string>("Como deve ser a planilha?")

  mensagem = signal<string | null>(null)
  status = signal<boolean>(true)

  ngOnInit() {
    this.onList(1)
  }

  onSubmit(event: Event) {
    const target = event.target as HTMLInputElement
    const arquivo = target.files

    if (!arquivo || !arquivo[0]) {
      const mensagem = 'Escolha uma planilha do tipo "xlsx"!'

      return
    }

    const formData = new FormData()
    formData.append('arquivo', arquivo[0])

    this.service.register(formData).subscribe({
      next: (res) => {
        const dados = res.dados
        const mensagem = res.menssagem
        const status = res.status

        this.mensagem.set(mensagem)
        this.status.set(status)
        
        window.location.reload();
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

  onList(pageNumber: number) {
    this.service.getallbatchsdetailsbyid(pageNumber).subscribe({
      next: (res) => {
        const dados = res.dados
        const page = res.dados.page
        const mensagem = res.menssagem
        const status = res.status

        this.pageSize.set(dados.pageSize)
        this.pageCount.set(dados.pageCount)
        this.tabelaLinhas.set(page)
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

  onPageChange(newPage: number) {
    this.pageNumber.set(newPage)
    this.onList(newPage)
  }

  onRemove(lote: DetailsHistoricoVendasLoteRes) {
    const idVendaLote = lote.idVendaLote;

    this.service.remove(idVendaLote).subscribe({
      next: () => {
        console.log('Excluído com sucesso!');

      },
      error: (err) => console.error('Erro ao excluir:', err)
    });
  }
}
