import { Component, input, output, EventEmitter } from '@angular/core';
import { KeyValuePipe } from '@angular/common'; // 1. Importe aqui
import { RouterLink } from '@angular/router';

@Component({
  imports: [KeyValuePipe, RouterLink],
  selector: 'app-listar-dinamico',
  styleUrl: './listar-dinamico.css',
  templateUrl: './listar-dinamico.html',
})
export class ListarDinamico<T extends object> {
  chave = input<keyof T>()
  colunas = input<string[]>([])
  linhas = input<T[]>([])
  ordemOriginal = () => 0

  pageNumber = input<number>(0)
  pageSize = input<number>(0)
  pageCount = input<number>(0)

  pageChange = output<number>()
  removeObject = output<T>()

  log = input<number>() //1 = true\ 0 = false
  trace = input<number>()
  nextPage() {
    const next = this.pageNumber() + 1

    this.pageChange.emit(next)
  }

  previousPage() {
    if (this.pageNumber() > 1) {
      const prev = this.pageNumber() - 1

      this.pageChange.emit(prev)
    }
  }

  remove(linha: T) {
    this.removeObject.emit(linha)
  }
}
