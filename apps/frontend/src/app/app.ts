import { Component, signal } from '@angular/core';
import { BackendApiClient } from '../generated/backend-api';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  protected readonly guideUrl = signal<string | null>(null);

  private readonly backend = new BackendApiClient('http://localhost:5080');

  constructor() {
    this.backend.getGuide().then((guide) => this.guideUrl.set(guide.url));
  }
}
