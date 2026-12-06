import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, within } from '@testing-library/angular';
import { createMock } from '@testing-library/angular/vitest-utils';

import { Roasts } from './roasts';
import { Roast, RoastsService } from './roasts-service';
import { Bean, BeansService } from '../beans/beans-service';
import { ActivatedRoute, convertToParamMap } from '@angular/router';
import userEvent from '@testing-library/user-event';

describe('roasts', () => {
    let mockRoastsService: RoastsService;
    let mockBeansService: BeansService;
    let savedRoasts: Roast[];

    beforeEach(async () => {
        mockRoastsService = createMock(RoastsService);
        mockBeansService = createMock(BeansService);
        savedRoasts = [];

        mockRoastsService.roastsOf = vi.fn(async () => savedRoasts);
        mockRoastsService.record = vi.fn(
            async (roasterId: string, duration: string, heat: number, beanId: string) => {
                savedRoasts.push({
                    id: `roast-${savedRoasts.length + 1}`,
                    duration,
                    heat,
                    beanId,
                });
            });
        mockBeansService.getBeans = vi.fn(async () => []);
    });

    let nextBeanId = 0;

    function bean(name: string): Bean {
        nextBeanId += 1;
        return { id: `bean-${nextBeanId}`, name };
    }

    async function startAddingRoast() {
        await userEvent.click(await screen.findByRole('button', { name: 'Add roast' }));
    }

    async function fillInRoast(duration: string, heat: string, beanName: string) {
        await userEvent.type(await screen.findByRole('textbox', { name: 'Duration' }), duration);
        await userEvent.type(await screen.findByRole('spinbutton', { name: 'Heat' }), heat);
        await userEvent.selectOptions(
            await screen.findByRole('combobox', { name: 'Bean' }),
            await screen.findByRole('option', { name: beanName }));
    }

    async function recordRoast(duration: string, heat: string, beanName: string) {
        await startAddingRoast();
        await fillInRoast(duration, heat, beanName);
        await userEvent.click(await screen.findByRole('button', { name: 'Save roast' }));
    }

    async function renderComponent(roasterId?: string): Promise<void> {
        if (!roasterId) roasterId = '65ef9064-384e-47a3-869c-9485f8d00b17';
        await render(Roasts,
            {
                componentProviders: [
                    {
                        provide: RoastsService,
                        useValue: mockRoastsService,
                    },
                    {
                        provide: BeansService,
                        useValue: mockBeansService,
                    },
                    {
                        provide: ActivatedRoute,
                        useValue: {
                            snapshot: {
                                paramMap: convertToParamMap({ roasterId }),
                            },
                        },
                    },
                ]
            },
        );
    }

    it('offers the beans the roaster has saved', async () => {
        mockBeansService.getBeans = vi.fn(async () => [bean('Milky cake'), bean('Lemongrass')]);

        await renderComponent();
        await startAddingRoast();

        const picker = await screen.findByRole('combobox', { name: 'Bean' });
        const options = within(picker).getAllByRole('option').map((option) => option.textContent?.trim());
        expect(options).toEqual(['Milky cake', 'Lemongrass']);
    });

    it('shows which bean a roast used', async () => {
        const milkyCake = bean('Milky cake');
        mockBeansService.getBeans = vi.fn(async () => [milkyCake]);

        await renderComponent();
        await recordRoast('10:00', '5', 'Milky cake');

        expect(mockRoastsService.record).toHaveBeenCalledWith(
            '65ef9064-384e-47a3-869c-9485f8d00b17', '10:00', 5, milkyCake.id);
        await screen.findByRole('cell', { name: 'Milky cake' });
        expect(screen.queryAllByRole('button', { name: 'Save roast' })).toEqual([]);
    });

    it('is able to cancel adding a roast', async () => {
        mockBeansService.getBeans = vi.fn(async () => [bean('Milky cake')]);

        await renderComponent();
        await startAddingRoast();
        await fillInRoast('10:00', '5', 'Milky cake');
        await userEvent.click(await screen.findByRole('button', { name: 'Cancel' }));

        expect(mockRoastsService.record).not.toHaveBeenCalled();
        expect(screen.queryAllByRole('button', { name: 'Save roast' })).toEqual([]);
        expect(screen.queryAllByRole('cell', { name: 'Milky cake' })).toEqual([]);
    });
});
