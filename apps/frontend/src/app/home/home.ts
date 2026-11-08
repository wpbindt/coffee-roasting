import { Component, signal } from '@angular/core';
import { BackendApiClient } from '../../generated/backend-api';
import { getBackendUrl } from '../backend-url';

@Component({
  selector: 'app-home',
  templateUrl: './home.html',
})
export class Home {
  protected readonly guideUrl = signal<string | null>(null);

  private readonly backend = new BackendApiClient(getBackendUrl());

  constructor() {
    this.backend.getGuide().then((guide) => this.guideUrl.set(guide.url));
  }
}
