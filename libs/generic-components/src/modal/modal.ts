import { Component, input, signal } from "@angular/core";

@Component({
    exportAs: 'modal',
    selector: 'modal',
    templateUrl: './modal.html',
})
export class Modal {
    private closed = signal<boolean>(true);

    public open() {
        this.closed.set(false);
    }

    public close() {
        this.closed.set(true);
    }
}
