import { Component, inject, signal } from '@angular/core';
import { GuideService } from './guide-service';
import { Button, Card } from '@coffee-roasting/generic-components';

@Component({
  selector: 'app-home',
  imports: [Button, Card],
  templateUrl: './home.html',
})
export class Home {
  protected readonly guideUrl = signal<string | null>(null);

  constructor() {
    inject(GuideService)
      .guideUrl()
      .then((url) => this.guideUrl.set(url));
  }

  protected openGuide(url: string) {
    window.location.href = url;
  }
}
