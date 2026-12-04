import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Roast, RoastsService } from './roasts-service';
import { Card } from '../card/card';
import { TextField } from '../text-field/text-field';
import { NumberField } from '../number-field/number-field';

@Component({
  selector: 'app-roasts',
  imports: [Card, TextField, NumberField],
  templateUrl: './roasts.html',
})
export class Roasts {
  protected readonly roasts = signal<Roast[]>([]);

  private readonly roastsService = inject(RoastsService);
  private readonly roasterId =
    inject(ActivatedRoute).snapshot.paramMap.get('roasterId') ?? '';

  constructor() {
    this.load();
  }

  protected async add(event: Event, duration: string, heat: number) {
    event.preventDefault();

    await this.roastsService.record(this.roasterId, duration, heat);
    await this.load();
  }

  private async load() {
    this.roasts.set(await this.roastsService.roastsOf(this.roasterId));
  }
}
