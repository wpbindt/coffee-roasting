import { Component, ElementRef, input, viewChild } from '@angular/core';

@Component({
  selector: 'number-field',
  templateUrl: './number-field.html',
  host: { class: 'flex flex-col gap-1' },
})
export class NumberField {
  readonly inputId = input.required<string>();
  readonly label = input.required<string>();
  readonly min = input<number>();
  readonly max = input<number>();

  private readonly inputEl =
    viewChild.required<ElementRef<HTMLInputElement>>('inputEl');

  get value(): number {
    return Number(this.inputEl().nativeElement.value);
  }
}
