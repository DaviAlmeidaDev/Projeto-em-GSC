import { Component, signal } from '@angular/core';

import { ImportarVendasService } from '../../services/importar-vendas/importar-vendas.service'
import { RegisterHistoricoVendasReq } from '../../models/requests/register-historico-vendas-req';
import { RegistrarDinamicoForm } from '../../components/registrar-dinamico-form/registrar-dinamico-form';
import { CampoInput } from '../../components/registrar-dinamico-form/models/campo-input';


@Component({
  imports: [RegistrarDinamicoForm],
  selector: 'app-importar-vendas',
  styleUrl: './importar-vendas.css',
  templateUrl: './importar-vendas.html',
})
export class ImportarVendas {
  camposInputs: CampoInput[] = [
    { nomeCampo: 'teste 1', typeCampo: 'text', placeholderCampo: 'teste 1...' },
    { nomeCampo: 'teste 2', typeCampo: 'number', placeholderCampo: 'teste 2...' }
  ]

  constructor(private importarVendasService: ImportarVendasService) { }

  register(event: Event): void {
    const target = event.target as HTMLInputElement
    const arquivos = target.files

    if (!arquivos || arquivos[0]) {
      return
    }

    const registerHistoricoVendasReq: RegisterHistoricoVendasReq = {
      arquivo: arquivos[0],
      idUsuario: 1
    };

    this.importarVendasService.register(registerHistoricoVendasReq).subscribe(response => {
      const dados = response.dados
      const mensagem = response.menssagem

      console.log(dados)
    })
  }

}
