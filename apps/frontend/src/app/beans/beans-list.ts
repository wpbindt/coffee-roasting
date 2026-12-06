import { Component, inject, signal, viewChild } from "@angular/core";
import { takeUntilDestroyed } from "@angular/core/rxjs-interop";
import { Bean, BeansService } from "./beans-service";
import { ActivatedRoute } from "@angular/router";
import { Button, Card, Modal, TextField } from "@coffee-roasting/generic-components";

@Component({ 
    imports: [Button, Card, Modal, TextField],
    templateUrl: './beans-list.html'
})
export class BeansList { 
    public readonly beans = signal<Bean[]>([]);
    protected readonly loaded = signal(false);
    private readonly modal = viewChild.required(Modal);

    private readonly beansService = inject(BeansService);
    private readonly roasterId = signal('');

    constructor() {
        // The router reuses this component when only the roaster changes, so the
        // beans have to follow the route rather than the constructor.
        inject(ActivatedRoute).paramMap
            .pipe(takeUntilDestroyed())
            .subscribe((params) => {
                this.roasterId.set(params.get('roasterId') ?? '');
                this.load();
            });
    }

    async load() {
        // Clearing this first keeps the previous roaster's beans off the screen
        // while the new roaster's are on their way.
        this.loaded.set(false);
        this.beans.set(await this.beansService.getBeans(this.roasterId()));
        this.loaded.set(true);
    }

    startAdding() {
        this.modal().open();
    }

    cancelAdding() {
        this.modal().close();
    }
    
    async saveBean(beanName: string) {
        await this.beansService.addBean(this.roasterId(), beanName);
        this.modal().close();
        await this.load();
    }
}
