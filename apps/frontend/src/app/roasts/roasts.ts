import { Component, computed, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Roast, RoastsService } from './roasts-service';
import { Bean, BeansService } from '../beans/beans-service';
import { Card, NumberField, SelectField, SelectFieldOption, TextField } from '@coffee-roasting/generic-components';

@Component({
  selector: 'app-roasts',
  imports: [Card, TextField, NumberField, SelectField],
  templateUrl: './roasts.html',
})
export class Roasts {
  protected readonly roasts = signal<Roast[]>([]);
  protected readonly beans = signal<Bean[]>([]);
  protected readonly beanOptions = computed<SelectFieldOption[]>(() => [
    { value: '', label: 'No bean' },
    ...this.beans().map((bean) => ({ value: bean.id, label: bean.name })),
  ]);

  private readonly roastsService = inject(RoastsService);
  private readonly beansService = inject(BeansService);
  private readonly roasterId =
    inject(ActivatedRoute).snapshot.paramMap.get('roasterId') ?? '';

  constructor() {
    this.load();
    this.loadBeans();
  }

  protected async add(event: Event, duration: string, heat: number, beanId: string) {
    event.preventDefault();

    await this.roastsService.record(this.roasterId, duration, heat, beanId);
    await this.load();
  }

  protected beanNameOf(roast: Roast): string {
    return this.beans().find((bean) => bean.id === roast.beanId)?.name ?? '';
  }

  private async load() {
    this.roasts.set(await this.roastsService.roastsOf(this.roasterId));
  }

  private async loadBeans() {
    this.beans.set(await this.beansService.getBeans(this.roasterId));
  }
}
