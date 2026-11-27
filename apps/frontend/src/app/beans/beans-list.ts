import { Component, inject, signal } from "@angular/core";
import { BeansService } from "./beans-service";
import { ActivatedRoute } from "@angular/router";

@Component({ 
    templateUrl: './beans-list.html'
})
export class BeansList { 
    public readonly beans = signal<string[]>([]);

    private readonly beansService = inject(BeansService);
    private readonly roasterId = inject(ActivatedRoute).snapshot.paramMap.get('roasterId') ?? '';

    constructor() {
        this.load();
    }

    async load() {
        this.beans.set(await this.beansService.getBeans(this.roasterId));
    }
}
