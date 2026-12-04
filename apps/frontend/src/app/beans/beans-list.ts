import { Component, inject, signal } from "@angular/core";
import { BeansService } from "./beans-service";
import { ActivatedRoute } from "@angular/router";
import { Card } from "../card/card";
import { TextField } from "../text-field/text-field";

@Component({ 
    imports: [Card, TextField],
    templateUrl: './beans-list.html'
})
export class BeansList { 
    public readonly beans = signal<string[]>([]);
    private adding = signal<boolean>(false);

    private readonly beansService = inject(BeansService);
    private readonly roasterId = inject(ActivatedRoute).snapshot.paramMap.get('roasterId') ?? '';

    constructor() {
        this.load();
    }

    async load() {
        this.beans.set(await this.beansService.getBeans(this.roasterId));
    }

    startAdding() {
        this.adding.set(true);
    }
    
    async saveBean(beanName: string) {
        await this.beansService.addBean(this.roasterId, beanName);
        this.adding.set(false);
        await this.load();
    }
}
