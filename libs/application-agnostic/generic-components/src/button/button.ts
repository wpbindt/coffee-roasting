import { Component, computed, input } from '@angular/core';

export type ButtonKind = 'primary' | 'secondary';

@Component({
  selector: 'button[kind]',
  templateUrl: './button.html',
  host: { '[class]': 'classes()' },
})
export class Button {
  readonly kind = input.required<ButtonKind>();

  protected readonly classes = computed(() => `${shared} ${perKind[this.kind()]}`);
}

const shared = 'rounded-card px-4 py-2 font-medium cursor-pointer';

const perKind: Record<ButtonKind, string> = {
  primary: 'bg-accent text-accent-ink hover:bg-accent-hover',
  secondary: 'border border-border hover:border-border-hover hover:bg-surface',
};
