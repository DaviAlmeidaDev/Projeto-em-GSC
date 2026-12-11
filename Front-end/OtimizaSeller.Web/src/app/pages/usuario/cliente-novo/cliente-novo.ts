import { Component, signal } from '@angular/core';
import { Router } from '@angular/router';

import { TituloDinamico } from '../../../components/titulo-dinamico/titulo-dinamico';


import { UsuarioService } from '../../../services/usuario/usuario.service';

import { RegisterUsuarioReq } from '../../../models/requests/register-usuario-req';

import { RegistrarDinamicoForm } from '../../../components/registrar-dinamico-form/registrar-dinamico-form';
import { CampoInput } from '../../../components/registrar-dinamico-form/models/campo-input';
import { ButtonMenssagem } from '../../../components/button-menssagem/button-menssagem';


@Component({
  imports: [RegistrarDinamicoForm, TituloDinamico, ButtonMenssagem],
  selector: 'app-cliente-novo',
  styleUrl: './cliente-novo.css',
  templateUrl: './cliente-novo.html',
})
export class ClienteNovo {
  titulo = signal<string>('Cadastro')
  descricao = signal<string>('Crie sua conta no OtimizaSeller para gerenciar seus estoques.')

  // private nomeButton = signal<string>('Cadastre-se')

  private campos = signal<CampoInput[]>([
    { nomeCampoReq: 'Nome', nomeCampoExibir: 'Nome', placeholderCampo: 'Digite seu nome...', typeCampo: 'text' },
    { nomeCampoReq: 'email', nomeCampoExibir: 'E-mail', placeholderCampo: 'Digite um e-mail para o login...', typeCampo: 'text' },
    { nomeCampoReq: 'senha', nomeCampoExibir: 'Senha', placeholderCampo: 'Crie uma senha segura...', typeCampo: 'text' },
    { nomeCampoReq: 'confirmaSenha', nomeCampoExibir: 'Confirmar senha', placeholderCampo: 'Digite novamente sua senha...', typeCampo: 'text' }
  ])

  private nomeButton = signal<string>('Cadastre-se')
  private voltarButton = signal<string>('/login')

  mensagem = signal<string | null>(null)
  status = signal<boolean>(true)

  constructor(private service: UsuarioService, private router: Router) { }

  onSubmit(dto: RegisterUsuarioReq) {
    this.service.registerCliente(dto).subscribe({
      next: (res) => {
        const dados = res.dados
        const mensagem = res.menssagem
        const status = res.status

        this.mensagem.set(mensagem)
        this.status.set(status)

        // localStorage.setItem('logado', JSON.stringify(dados))
        this.router.navigate(['/login'])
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
