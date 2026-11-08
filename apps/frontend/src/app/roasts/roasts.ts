import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Roast, RoastsService } from './roasts-service';

@Component({
  selector: 'app-roasts',
  templateUrl: './roasts.html',
})
export class Roasts {
  protected readonly roasts = signal<Roast[]>([]);

  private readonly roastsService = inject(RoastsService);
  private readonly roasterId = Number(
    inject(ActivatedRoute).snapshot.paramMap.get('roasterId'),
  );

  constructor() {
    this.load();
  }

  protected async add(event: Event, duration: string, heat: string) {
    event.preventDefault();

    await this.roastsService.record(this.roasterId, duration, Number(heat));
    await this.load();
  }

  private async load() {
    this.roasts.set(await this.roastsService.roastsOf(this.roasterId));
  }
}
