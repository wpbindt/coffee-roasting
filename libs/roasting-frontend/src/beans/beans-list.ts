import { Component, inject, signal, viewChild } from "@angular/core";
import { Bean, BeansService } from "./beans-service";
import { CURRENT_ROASTER } from "../current-roaster";
import { Button, Card, Modal, TextField } from "@coffee-roasting/generic-components";

@Component({ 
    imports: [Button, Card, Modal, TextField],
    templateUrl: './beans-list.html'
})
export class BeansList { 
    public readonly beans = signal<Bean[]>([]);
    private readonly modal = viewChild.required(Modal);

    private readonly beansService = inject(BeansService);
    private readonly roasterId = inject(CURRENT_ROASTER);

    constructor() {
        this.load();
    }

    async load() {
        this.beans.set(await this.beansService.getBeans(this.roasterId()));
    }

    startAdding() {
        this.modal().open();
    }

    cancelAdding() {
        this.modal().close();
    }
    
    async saveBean(beanName: string, variety: string, process: string, origin: string) {
        await this.beansService.addBean(
            this.roasterId(),
            beanName,
            variety || undefined,
            process || undefined,
            origin || undefined,
        );
        this.modal().close();
        await this.load();
    }
}
