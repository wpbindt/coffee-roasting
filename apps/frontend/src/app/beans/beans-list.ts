import { Component, inject, signal } from "@angular/core";
import { BeansService } from "./beans-service";

@Component({ 
    templateUrl: './beans-list.html'
})
export class BeansList { 
    public readonly beans = signal<string[]>([]);

    beansService = inject(BeansService);

    constructor() {
        this.load();
    }

    async load() {
        this.beans.set(await this.beansService.getBeans('hi'));
    }
}