import { Component, input } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-titulo-dinamico',
  styleUrl: './titulo-dinamico.css',
  templateUrl: './titulo-dinamico.html',
})
export class TituloDinamico {
  titulo = input<string>()
  descricao = input<string>()
}
