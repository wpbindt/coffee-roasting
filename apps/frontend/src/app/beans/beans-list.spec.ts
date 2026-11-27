import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/angular';
import { createMock } from '@testing-library/angular/vitest-utils';

import { BeansList } from './beans-list';
import { BeansService } from './beans-service';

describe('beans-list', () => {
    let mockBeansService: BeansService;

    beforeEach(async () => {
        mockBeansService = createMock(BeansService);
    });

    async function renderComponent(): Promise<void> {
        await render(BeansList,
            { 
                componentProviders: [
                    {
                        provide: BeansService,
                        useValue: mockBeansService,
                    }
                ]
            },
        );
    }

    it('renders "Beans"', async () => {
        mockBeansService.getBeans = vi.fn(async () => ['Milky cake', 'Colombian express'])

        await renderComponent();

        const beansTitle = screen.getByText('Beans');
        expect(beansTitle).toBeTruthy();
    });

    it('renders Beans', async () => {
        mockBeansService.getBeans = vi.fn(async () => ['Milky cake', 'Colombian express'])

        await renderComponent();

        const bean1Title = screen.getByText('Milky cake');
        const bean2Title = screen.getByText('Colombian express');
        expect(bean1Title).toBeTruthy();
        expect(bean2Title).toBeTruthy();
    });
});