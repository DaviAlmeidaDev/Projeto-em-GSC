import { Component, input } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-card-medio',
  styleUrl: './card-medio.css',
  templateUrl: './card-medio.html',
})
export class CardMedio {
  tituloCard = input<string>()
}
