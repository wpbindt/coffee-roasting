import { Component, computed, inject, signal, viewChild } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Roast, RoastsService } from './roasts-service';
import { Bean, BeansService } from '../beans/beans-service';
import { Button, Card, Modal, NumberField, SelectField, SelectFieldOption, TextField } from '@coffee-roasting/generic-components';

@Component({
  selector: 'app-roasts',
  imports: [Button, Card, Modal, TextField, NumberField, SelectField],
  templateUrl: './roasts.html',
})
export class Roasts {
  protected readonly roasts = signal<Roast[]>([]);
  protected readonly beans = signal<Bean[]>([]);
  protected readonly beanOptions = computed<SelectFieldOption[]>(() =>
    this.beans().map((bean) => ({ value: bean.id, label: bean.name })));

  private readonly modal = viewChild.required(Modal);

  private readonly roastsService = inject(RoastsService);
  private readonly beansService = inject(BeansService);
  private readonly roasterId =
    inject(ActivatedRoute).snapshot.paramMap.get('roasterId') ?? '';

  constructor() {
    this.load();
  }

  protected startAdding() {
    this.modal().open();
  }

  protected cancelAdding() {
    this.modal().close();
  }

  protected async saveRoast(duration: string, heat: number, beanId: string) {
    await this.roastsService.record(this.roasterId, duration, heat, beanId);
    this.modal().close();
    await this.load();
  }

  protected beanNameOf(roast: Roast): string {
    return this.beans().find((bean) => bean.id === roast.beanId)?.name ?? '';
  }

  // A roast only renders a bean name once its bean is known, so the two are
  // loaded together.
  private async load() {
    const [roasts, beans] = await Promise.all([
      this.roastsService.roastsOf(this.roasterId),
      this.beansService.getBeans(this.roasterId),
    ]);
    this.roasts.set(roasts);
    this.beans.set(beans);
  }
}
