import { Component, contentChild, signal, TemplateRef } from "@angular/core";
import { NgTemplateOutlet } from "@angular/common";

@Component({
    exportAs: 'modal',
    selector: 'modal',
    imports: [NgTemplateOutlet],
    templateUrl: './modal.html',
})
export class Modal {
    private readonly content = contentChild.required(TemplateRef);
    private closed = signal<boolean>(true);

    public open() {
        this.closed.set(false);
    }

    public close() {
        this.closed.set(true);
    }
}
