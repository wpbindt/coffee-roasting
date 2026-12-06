import { Component, ElementRef, input, viewChild } from '@angular/core';

export interface SelectFieldOption {
  value: string;
  label: string;
}

@Component({
  selector: 'select-field',
  templateUrl: './select-field.html',
  host: { class: 'flex flex-col gap-1' },
})
export class SelectField {
  readonly inputId = input.required<string>();
  readonly label = input.required<string>();
  readonly options = input.required<readonly SelectFieldOption[]>();

  private readonly inputEl =
    viewChild.required<ElementRef<HTMLSelectElement>>('inputEl');

  get value(): string {
    return this.inputEl().nativeElement.value;
  }
}
