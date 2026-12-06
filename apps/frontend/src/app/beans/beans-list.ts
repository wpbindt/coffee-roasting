import { Component, inject, signal, viewChild } from "@angular/core";
import { Bean, BeansService } from "./beans-service";
import { ActivatedRoute } from "@angular/router";
import { Button, Card, Modal, TextField } from "@coffee-roasting/generic-components";

@Component({ 
    imports: [Button, Card, Modal, TextField],
    templateUrl: './beans-list.html'
})
export class BeansList { 
    public readonly beans = signal<Bean[]>([]);
    private readonly modal = viewChild.required(Modal);

    private readonly beansService = inject(BeansService);
    private readonly roasterId = inject(ActivatedRoute).snapshot.paramMap.get('roasterId') ?? '';

    constructor() {
        this.load();
    }

    async load() {
        this.beans.set(await this.beansService.getBeans(this.roasterId));
    }

    startAdding() {
        this.modal().open();
    }

    cancelAdding() {
        this.modal().close();
    }
    
    async saveBean(beanName: string) {
        await this.beansService.addBean(this.roasterId, beanName);
        this.modal().close();
        await this.load();
    }
}
