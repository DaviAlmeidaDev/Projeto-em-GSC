import { Component, input } from '@angular/core';
import { KeyValuePipe } from '@angular/common'; // 1. Importe aqui

@Component({
  imports: [KeyValuePipe],
  selector: 'app-listar-dinamico',
  styleUrl: './listar-dinamico.css',
  templateUrl: './listar-dinamico.html',
})
export class ListarDinamico<T> {
  colunas = input<string[]>([])
  lista = input<T[]>([])
  ordemOriginal = () => 0
}
