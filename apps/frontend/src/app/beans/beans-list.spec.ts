import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/angular';
import { createMock } from '@testing-library/angular/vitest-utils';

import { BeansList } from './beans-list';
import { BeansService } from './beans-service';

describe('beans-list', () => {
    it('renders "Beans"', async () => {
        const mockBeansService = createMock(BeansService);
        mockBeansService.getBeans = vi.fn(async () => ['Milky cake', 'Colombian express'])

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

        const beansTitle = screen.getByText('Beans');
        expect(beansTitle).toBeTruthy();
    });

    it('renders Beans', async () => {
        const mockBeansService = createMock(BeansService);
        mockBeansService.getBeans = vi.fn(async () => ['Milky cake', 'Colombian express'])

        await render(
            BeansList, 
            { 
                componentProviders: [
                    {
                        provide: BeansService,
                        useValue: mockBeansService,
                    }
                ]
            },
        )

        const bean1Title = screen.getByText('Milky cake');
        const bean2Title = screen.getByText('Colombian express');
        expect(bean1Title).toBeTruthy();
        expect(bean2Title).toBeTruthy();
    });
});