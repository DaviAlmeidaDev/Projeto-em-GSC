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

@Component({
  imports: [RegistrarDinamicoForm, Menu, TituloDinamico],
  selector: 'app-perfil',
  styleUrl: './perfil.css',
  templateUrl: './perfil.html',
})
export class Perfil implements OnInit {
  usuario = signal<DetailsUsuarioRes | undefined>(undefined)

  titulo = signal<string>('Detalhes do estoque')
  descricao = signal<string>('Gerencie e acompanhe seus produtos em estoque.')

  private campos = signal<CampoInput[]>([
    { nomeCampoReq: 'idUsuario', nomeCampoExibir: 'ID', placeholderCampo: 'Nome', typeCampo: 'text' },

    { nomeCampoReq: 'nomeUsuario', nomeCampoExibir: 'Nome', placeholderCampo: 'Nome', typeCampo: 'text' },
    { nomeCampoReq: 'email', nomeCampoExibir: 'E-mail', placeholderCampo: 'Insira um e-mail válido', typeCampo: 'text' },
    { nomeCampoReq: 'ativo', nomeCampoExibir: 'Ativo', placeholderCampo: 'As senhas devem ser iguais', typeCampo: 'text' }
  ])

  nomeButton = signal<string>('Enviar')
  voltarButton = signal<string>('/estoque')

  constructor(private service: UsuarioService, private router: Router, private route: ActivatedRoute) { }

  ngOnInit() {
    this.service.getDetails().subscribe({
      next: (res) => {
        const dados = res.dados
        const mesagem = res.menssagem
        const status = res.status

        this.usuario.set(dados)
        console.log(dados)
      },

      error: (err) => {
        const dados = err.error.dados
        const mesagem = err.error.menssagem
        const status = err.error.status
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
