import { Component, signal } from '@angular/core';
import { LucideCloudUpload } from '@lucide/angular';

import { ImportarVendasService } from '../../services/importar-vendas/importar-vendas.service'
import { RegisterHistoricoVendasReq } from '../../models/requests/register-historico-vendas-req';
import { CampoInput } from '../../components/registrar-dinamico-form/models/campo-input';

import { CardMedio } from './components/card-medio/card-medio';

@Component({
  imports: [LucideCloudUpload, CardMedio],
  selector: 'app-importar-vendas',
  styleUrl: './importar-vendas.css',
  templateUrl: './importar-vendas.html',
})
export class ImportarVendas {

  constructor(private service: ImportarVendasService) { }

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
