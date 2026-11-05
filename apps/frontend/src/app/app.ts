import { Component, signal } from '@angular/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  protected readonly guideUrl = signal<string | null>(null);

  constructor() {
    fetch('http://localhost:5080/guide')
      .then((response) => response.json())
      .then((guide) => this.guideUrl.set(guide.url));
  }
}
