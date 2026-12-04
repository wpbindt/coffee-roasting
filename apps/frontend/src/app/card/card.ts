import { Component, input } from '@angular/core';

@Component({
  selector: 'card',
  templateUrl: './card.html',
  host: { class: 'block' },
})
export class Card {
  readonly heading = input.required<string>();
}
