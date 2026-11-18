import { Component, OnInit, signal } from '@angular/core';
import { LucideCloudUpload } from '@lucide/angular';

import { ImportarVendasService } from '../../services/importar-vendas/importar-vendas.service'
import { DetailsHistoricoVendasLoteRes } from '../../models/responses/details-historico-vendas-lote-res';

import { TituloDinamico } from '../../components/titulo-dinamico/titulo-dinamico';
import { CardMedio } from './components/card-medio/card-medio';
import { ListarDinamico } from '../../components/listar-dinamico/listar-dinamico';


@Component({
  imports: [LucideCloudUpload, CardMedio, ListarDinamico, TituloDinamico],
  selector: 'app-importar-vendas',
  styleUrl: './importar-vendas.css',
  templateUrl: './importar-vendas.html',
})
export class ImportarVendas implements OnInit {
  tabelaColunas = signal<string[]>(['Número de Importação', 'Data de Importação'])
  tabelaLinhas = signal<DetailsHistoricoVendasLoteRes[]>([])

  titulo = signal<string>('Importar Vendas')
  descricao = signal<string>('Envie sua planilha com os registros diários de vendas.')

  constructor(private service: ImportarVendasService) { }

  ngOnInit(): void {
    // this.service.getallbatchsdetailsbyid(1).subscribe(response => {
    //   const dados = response.dados
    //   const mensagem = response.menssagem
    //   const status = response.status

    //   this.tabelaLinhas.set(dados)
    // })
  }

  register(event: Event): void {
    const target = event.target as HTMLInputElement
    const arquivos = target.files

    if (!arquivos || !arquivos[0]) {
      const mensagem = 'Escolha uma planilha do tipo "xlsx"!'

      return
    }

    const formData = new FormData()
    formData.append('arquivo', arquivos[0])
    formData.append('idUsuario', '1')

    this.service.register(formData).subscribe(response => {
      const dados = response.dados
      const mensagem = response.menssagem
      const status = response.status

      if (status == false) {
        status

        return
      }
    })
  }
}
