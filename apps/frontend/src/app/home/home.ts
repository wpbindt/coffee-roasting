import { Component, inject, signal } from '@angular/core';
import { GuideService } from './guide-service';
import { Card } from '@coffee-roasting/generic-components';

@Component({
  selector: 'app-home',
  imports: [Card],
  templateUrl: './home.html',
})
export class Home {
  protected readonly guideUrl = signal<string | null>(null);

  constructor() {
    inject(GuideService)
      .guideUrl()
      .then((url) => this.guideUrl.set(url));
  }
}
