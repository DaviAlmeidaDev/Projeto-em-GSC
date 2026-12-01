import { Component, signal } from '@angular/core';

import { TituloDinamico } from '../../components/titulo-dinamico/titulo-dinamico';
import { Menu } from '../../components/menu/menu';
import { Dashboard } from '../../components/dashboard/dashboard';

@Component({
  imports: [TituloDinamico, Menu, Dashboard],
  selector: 'app-previsao',
  styleUrl: './previsao.css',
  templateUrl: './previsao.html',
})
export class Previsao {
  titulo = signal<string>('Previsão')
  descricao = signal<string>('Visualize previsões de vendas e estoque com base em dados históricos para apoiar suas decisões.')
}
  