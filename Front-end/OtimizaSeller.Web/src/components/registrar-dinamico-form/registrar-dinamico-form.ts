import { Component, computed, input, signal } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-registrar-dinamico-form',
  styleUrl: './registrar-dinamico-form.css',
  templateUrl: './registrar-dinamico-form.html',
})
export class RegistrarDinamicoForm {
  inputs = input<number>(1)
  // inputs = computed(() => Array.from({ length: this.quantidade() }))
  
  // labels = signal(<string[]>['Padrão'])
    // quantidade = input<number>(0);
  labels = input<string[]>([]);
}


