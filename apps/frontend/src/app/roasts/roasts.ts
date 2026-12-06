import { Component, computed, inject, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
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
  protected readonly loaded = signal(false);
  protected readonly beanOptions = computed<SelectFieldOption[]>(() =>
    this.beans().map((bean) => ({ value: bean.id, label: bean.name })));

  private readonly modal = viewChild.required(Modal);

  private readonly roastsService = inject(RoastsService);
  private readonly beansService = inject(BeansService);
  private readonly roasterId = signal('');

  constructor() {
    // The router reuses this component when only the roaster changes, so the
    // roasts have to follow the route rather than the constructor.
    inject(ActivatedRoute).paramMap
      .pipe(takeUntilDestroyed())
      .subscribe((params) => {
        this.roasterId.set(params.get('roasterId') ?? '');
        this.load();
      });
  }

  protected startAdding() {
    this.modal().open();
  }

  protected cancelAdding() {
    this.modal().close();
  }

  protected async saveRoast(duration: string, heat: number, beanId: string) {
    await this.roastsService.record(this.roasterId(), duration, heat, beanId);
    this.modal().close();
    await this.load();
  }

  protected beanNameOf(roast: Roast): string {
    return this.beans().find((bean) => bean.id === roast.beanId)?.name ?? '';
  }

  // A roast only renders a bean name once its bean is known, so the two are
  // loaded together.
  private async load() {
    this.loaded.set(false);
    const [roasts, beans] = await Promise.all([
      this.roastsService.roastsOf(this.roasterId()),
      this.beansService.getBeans(this.roasterId()),
    ]);
    this.roasts.set(roasts);
    this.beans.set(beans);
    this.loaded.set(true);
  }
}
