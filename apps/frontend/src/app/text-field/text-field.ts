import { Component, ElementRef, input, viewChild } from '@angular/core';

@Component({
  selector: 'text-field',
  templateUrl: './text-field.html',
  host: { class: 'flex flex-col gap-1' },
})
export class TextField {
  readonly inputId = input.required<string>();
  readonly label = input.required<string>();
  readonly placeholder = input<string>();

  private readonly inputEl =
    viewChild.required<ElementRef<HTMLInputElement>>('inputEl');

  get value(): string {
    return this.inputEl().nativeElement.value;
  }
}
