import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import {
  BackendApiClient,
  NewRoast,
  RoastResponse,
} from '../../generated/backend-api';
import { getBackendUrl } from '../backend-url';

@Component({
  selector: 'app-roasts',
  templateUrl: './roasts.html',
})
export class Roasts {
  protected readonly roasts = signal<RoastResponse[]>([]);

  private readonly backend = new BackendApiClient(getBackendUrl());
  private readonly roasterId = Number(
    inject(ActivatedRoute).snapshot.paramMap.get('roasterId'),
  );

  constructor() {
    this.load();
  }

  protected display(duration: string): string {
    const [, minutes, seconds] = duration.split(':');
    return `${minutes}:${seconds}`;
  }

  protected async add(event: Event, duration: string, heat: string) {
    event.preventDefault();

    const roast = new NewRoast();
    roast.duration = `00:${duration}`;
    roast.heat = Number(heat);

    await this.backend.addRoast(this.roasterId, roast);
    await this.load();
  }

  private async load() {
    this.roasts.set(await this.backend.getRoasts(this.roasterId));
  }
}
