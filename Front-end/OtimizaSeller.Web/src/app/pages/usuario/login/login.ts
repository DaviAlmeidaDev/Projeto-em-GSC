import { Component, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Router } from '@angular/router';

import { UsuarioService } from '../../../services/usuario/usuario.service';

import { LoginUsuarioReq } from '../../../models/requests/login-usuario-req';

import { RegistrarDinamicoForm } from '../../../components/registrar-dinamico-form/registrar-dinamico-form';
import { CampoInput } from '../../../components/registrar-dinamico-form/models/campo-input';

@Component({
  imports: [RouterLink, RegistrarDinamicoForm],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
  nomeButton = signal<string>('login')
  campos = signal<CampoInput[]>([
    { nomeCampoReq: 'email', nomeCampoExibir: 'E-mail', placeholderCampo: 'Insira um e-mail válido', typeCampo: 'text' },
    { nomeCampoReq: 'senha', nomeCampoExibir: 'Senha', placeholderCampo: 'Insira uma senha válida', typeCampo: 'text' },
  ])

  constructor(private service: UsuarioService, private router: Router) { }

  onSubmit(dto: LoginUsuarioReq) {
    this.service.login(dto).subscribe({
      next: (res) => {
        const dados = res.dados
        const mesagem = res.menssagem
        const status = res.status

        localStorage.setItem('logado', JSON.stringify(dados))
        this.router.navigate(['/estoque'])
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
