import { Component, signal } from '@angular/core';
import { Router } from '@angular/router';

import { UsuarioService } from '../../../services/usuario/usuario.service';

import { RegisterUsuarioReq } from '../../../models/requests/register-usuario-req';

import { RegistrarDinamicoForm } from '../../../components/registrar-dinamico-form/registrar-dinamico-form';
import { CampoInput } from '../../../components/registrar-dinamico-form/models/campo-input';
import { Menu } from '../../../components/menu/menu';

@Component({
  imports: [RegistrarDinamicoForm, Menu],
  selector: 'app-cliente-novo',
  styleUrl: './cliente-novo.css',
  templateUrl: './cliente-novo.html',
})
export class ClienteNovo {
  private nomeButton = signal<string>('Cadastra-se')
  private campos = signal<CampoInput[]>([
    { nomeCampoReq: 'Nome', nomeCampoExibir: 'Nome', placeholderCampo: 'Nome', typeCampo: 'text' },
    { nomeCampoReq: 'email', nomeCampoExibir: 'E-mail', placeholderCampo: 'Insira um e-mail válido', typeCampo: 'text' },
    { nomeCampoReq: 'senha', nomeCampoExibir: 'Senha', placeholderCampo: 'Insira uma senha válida', typeCampo: 'text' },
    { nomeCampoReq: 'confirmaSenha', nomeCampoExibir: 'Confirmar senha', placeholderCampo: 'As senhas devem ser iguais', typeCampo: 'text' }
  ])

  constructor(private service: UsuarioService, private router: Router) { }

  onSubmit(dto: RegisterUsuarioReq) {
    this.service.registerCliente(dto).subscribe({
      next: (res) => {
        const dados = res.dados
        const mesagem = res.menssagem
        const status = res.status


        // localStorage.setItem('logado', JSON.stringify(dados))
        this.router.navigate(['/login'])
      },

      error: (err) => {
        const dados = err.error.dados
        const mesagem = err.error.menssagem
        const status = err.error.status

        console.log(dados)
        console.log(mesagem)
        console.log(status)
      }
    })
  }
}
