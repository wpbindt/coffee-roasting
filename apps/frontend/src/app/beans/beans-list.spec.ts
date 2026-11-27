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
        mockBeansService.getBeans = vi.fn(async () => ['Milky cake', 'Colombian express']);

        await renderComponent();

        const beansTitle = screen.getByText('Beans');
        expect(beansTitle).toBeTruthy();
    });

    it('renders Beans', async () => {
        mockBeansService.getBeans = vi.fn(async () => ['Milky cake', 'Colombian express']);

        await renderComponent();

        const bean1Title = screen.getByText('Milky cake');
        const bean2Title = screen.getByText('Colombian express');
        expect(bean1Title).toBeTruthy();
        expect(bean2Title).toBeTruthy();
    });

    it.skip('renders the right beans for the right roaster', async () => {
        const roaster1 = '322b5fed-932d-4fdc-982c-6f1b4355da78';
        const roaster2 = 'cebfc7c5-dfca-4359-b266-2e2f4d6ad172';
        mockBeansService.getBeans = vi.fn(async (roasterId: string) => {
            if (roasterId === roaster1) {
                return ['Milky cake', 'Colombian express'];
            }
            return ['Kenya'];
        });

        await renderComponent();

        await screen.findByText('Kenya');
        expect(screen.queryByText('Milky cake')).toBeNull();
    });
});
