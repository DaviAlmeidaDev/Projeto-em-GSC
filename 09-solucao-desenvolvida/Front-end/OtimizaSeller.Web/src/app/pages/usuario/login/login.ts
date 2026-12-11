import { Component, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Router } from '@angular/router';

import { TituloDinamico } from '../../../components/titulo-dinamico/titulo-dinamico';


import { UsuarioService } from '../../../services/usuario/usuario.service';

import { LoginUsuarioReq } from '../../../models/requests/login-usuario-req';

import { RegistrarDinamicoForm } from '../../../components/registrar-dinamico-form/registrar-dinamico-form';
import { CampoInput } from '../../../components/registrar-dinamico-form/models/campo-input';
import { ButtonMenssagem } from '../../../components/button-menssagem/button-menssagem';

@Component({
  imports: [TituloDinamico, RouterLink, RegistrarDinamicoForm, ButtonMenssagem],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
  titulo = signal<string>('Login')
  descricao = signal<string>('Acesse sua conta para gerenciar vendas, estoque e previsões no OtimizaSeller.')
  nomeButton = signal<string>('login')
  campos = signal<CampoInput[]>([
    { nomeCampoReq: 'email', nomeCampoExibir: 'E-mail', placeholderCampo: 'Digite seu e-mail para login...', typeCampo: 'text' },
    { nomeCampoReq: 'senha', nomeCampoExibir: 'Senha', placeholderCampo: 'Digite sua senha...', typeCampo: 'text' },
  ])

  mensagem = signal<string | null>(null)
  status = signal<boolean>(true)

  constructor(private service: UsuarioService, private router: Router) { }

  onSubmit(dto: LoginUsuarioReq) {
    this.service.login(dto).subscribe({
      next: (res) => {
        const dados = res.dados
        const mensagem = res.menssagem
        const status = res.status

        this.mensagem.set(mensagem)
        this.status.set(status)

        localStorage.setItem('logado', JSON.stringify(dados))
        this.router.navigate(['/estoque'])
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
