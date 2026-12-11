import { Component, signal, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ActivatedRoute } from '@angular/router';

import { UsuarioService } from '../../../services/usuario/usuario.service';

import { UpdateUsuarioReq } from '../../../models/requests/update-usuario-req';
import { DetailsUsuarioRes } from '../../../models/responses/details-usuario-res';

import { RegistrarDinamicoForm } from '../../../components/registrar-dinamico-form/registrar-dinamico-form';
import { CampoInput } from '../../../components/registrar-dinamico-form/models/campo-input';
import { Menu } from '../../../components/menu/menu';

import { TituloDinamico } from '../../../components/titulo-dinamico/titulo-dinamico';
import { ButtonMenssagem } from '../../../components/button-menssagem/button-menssagem';

@Component({
  imports: [RegistrarDinamicoForm, Menu, TituloDinamico, ButtonMenssagem],
  selector: 'app-perfil',
  styleUrl: './perfil.css',
  templateUrl: './perfil.html',
})
export class Perfil implements OnInit {
  log = signal<number>(1)

  usuario = signal<DetailsUsuarioRes | undefined>(undefined)

  titulo = signal<string>('Pefil')
  descricao = signal<string>('Gerencie seu perfil.')

  private campos = signal<CampoInput[]>([
    { nomeCampoReq: 'idUsuario', nomeCampoExibir: 'ID', placeholderCampo: 'Identificador do perfil...', typeCampo: 'text' },

    { nomeCampoReq: 'nomeUsuario', nomeCampoExibir: 'Nome', placeholderCampo: 'Digite seu nome...', typeCampo: 'text' },
    { nomeCampoReq: 'email', nomeCampoExibir: 'E-mail', placeholderCampo: 'Digite o e-mail para login...', typeCampo: 'text' },
    { nomeCampoReq: 'ativo', nomeCampoExibir: 'Ativo', placeholderCampo: 'O perfil está ativo?.', typeCampo: 'text' }
  ])

  nomeButton = signal<string>('Enviar')
  voltarButton = signal<string>('/estoque')

  mensagem = signal<string | null>(null)
  status = signal<boolean>(true)

  constructor(private service: UsuarioService, private router: Router, private route: ActivatedRoute) { }

  ngOnInit() {
    this.service.getDetails().subscribe({
      next: (res) => {
        const dados = res.dados
        const mensagem = res.menssagem
        const status = res.status

        this.usuario.set(dados)
      
        this.mensagem.set(mensagem)
        this.status.set(status)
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

  onSubmit(dto: DetailsUsuarioRes) {
    this.service.updateDetails(dto).subscribe({
      next: (res) => {
        const dados = res.dados
        const mesagem = res.menssagem
        const status = res.status
      },

      error: (err) => {
        const dados = err.error.dados
        const mesagem = err.error.menssagem
        const status = err.error.status
      }
    })
  }

}
