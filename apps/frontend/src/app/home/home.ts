import { Component, inject, signal } from '@angular/core';
import { GuideService } from './guide-service';

@Component({
  selector: 'app-home',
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
