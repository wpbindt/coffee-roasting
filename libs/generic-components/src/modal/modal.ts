import { Component, input, signal } from "@angular/core";

@Component({
    selector: 'modal',
    templateUrl: './modal.html',
})
export class Modal {
    public readonly open = input.required<string>()
}
