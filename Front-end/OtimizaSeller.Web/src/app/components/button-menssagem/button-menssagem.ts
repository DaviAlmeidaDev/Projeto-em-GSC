import { Component, input, model } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-button-menssagem',
  styleUrl: './button-menssagem.css',
  templateUrl: './button-menssagem.html',
})
export class ButtonMenssagem {
  mensagem = model<string | null>(null)
  status = input<boolean>()

  onSair(){
    this.mensagem.set(null)
     console.log("ativo")
  }
}
