import { describe, it, expect, vi, beforeEach } from 'vitest';
import { signal } from '@angular/core';
import { render, screen } from '@testing-library/angular';
import { createMock } from '@testing-library/angular/vitest-utils';

import { BeansList } from './beans-list';
import { Bean, BeansService } from './beans-service';
import userEvent from '@testing-library/user-event';
import { CURRENT_ROASTER } from '../current-roaster';

describe('beans-list', () => {
    let mockBeansService: BeansService;

    beforeEach(async () => {
        mockBeansService = createMock(BeansService);
    });

    let nextBeanId = 0;

    function bean(name: string): Bean {
        nextBeanId += 1;
        return { id: `bean-${nextBeanId}`, name };
    }

    async function addBean(beanName: string) {
        const addBeanButton = await screen.findByRole('button', { name: 'Add bean' });
        await userEvent.click(addBeanButton);
        const beanNameField = await screen.findByRole('textbox', { name: 'Bean name' });
        await userEvent.type(beanNameField, beanName)
        const saveButton = await screen.findByRole('button', { name: 'Save bean' });
        await userEvent.click(saveButton)
    }

    async function renderComponent(roasterId?: string): Promise<void> {
        if (!roasterId) roasterId = '65ef9064-384e-47a3-869c-9485f8d00b17';
        await render(BeansList,
            { 
                componentProviders: [
                    {
                        provide: BeansService,
                        useValue: mockBeansService,
                    },
                    {
                        provide: CURRENT_ROASTER,
                        useValue: signal(roasterId),
                    },
                ]
            },
        );
    }

    it('renders "Beans"', async () => {
        mockBeansService.getBeans = vi.fn(async () => [bean('Milky cake'), bean('Colombian express')]);

        await renderComponent();

        await screen.findByText('Beans');
    });

    it('renders Beans', async () => {
        mockBeansService.getBeans = vi.fn(async () => [bean('Milky cake'), bean('Colombian express')]);

        await renderComponent();

        await screen.findByText('Milky cake');
        await screen.findByText('Colombian express');
        const noBeansMessage = screen.queryByText('No beans added yet.');
        expect(noBeansMessage).toBeNull();
    });

    it('shows a nice message when there are no beans', async () => {
        mockBeansService.getBeans = vi.fn(async () => []);

        await renderComponent();

        await screen.findByText('No beans added yet.')
    });

    it('renders the right beans for the right roaster', async () => {
        const roaster1 = '322b5fed-932d-4fdc-982c-6f1b4355da78';
        mockBeansService.getBeans = vi.fn(async (roasterId: string) => {
            if (roasterId === roaster1) {
                return [bean('Kenya')];
            }
            return [bean('Milky cake'), bean('Colombian express')];
        });

        await renderComponent(roaster1);

        await screen.findByText('Kenya');
        expect(screen.queryByText('Milky cake')).toBeNull();
    });

    it('has an add bean button', async () => {
        const savedBeans: Bean[] = [];
        mockBeansService.getBeans = vi.fn(async (roasterId: string) => {
            return savedBeans;
        });
        mockBeansService.addBean = vi.fn(async (roasterId: string, beanName: string) => {
            savedBeans.push(bean(beanName));
        });

        await renderComponent();
        await addBean('Milky cake');

        await screen.findByText('Milky cake');
        expect(await screen.queryAllByRole('button', { name: 'Save bean' })).toEqual([]);
    });

    it('is able to save two beans', async () => {
        const savedBeans: Bean[] = [];
        mockBeansService.getBeans = vi.fn(async (roasterId: string) => {
            return savedBeans;
        });
        mockBeansService.addBean = vi.fn(async (roasterId: string, beanName: string) => {
            savedBeans.push(bean(beanName));
        });

        await renderComponent();
        await addBean('Milky cake');
        await addBean('Caturai');

        await screen.findByText('Milky cake');
        await screen.findByText('Caturai');
    });

    it('is able to cancel adding a bean', async () => {
        const savedBeans: Bean[] = [];
        mockBeansService.getBeans = vi.fn(async (roasterId: string) => {
            return savedBeans;
        });
        mockBeansService.addBean = vi.fn(async (roasterId: string, beanName: string) => {
            savedBeans.push(bean(beanName));
        });

        await renderComponent();

        const addBeanButton = await screen.findByRole('button', { name: 'Add bean' });
        await userEvent.click(addBeanButton);
        const beanNameField = await screen.findByRole('textbox', { name: 'Bean name' });
        await userEvent.type(beanNameField, 'Milky cake');
        const cancelButton = await screen.findByRole('button', { name: 'Cancel' });
        await userEvent.click(cancelButton);

        expect(screen.queryAllByRole('button', { name: 'Save bean' })).toEqual([]);
        expect(screen.queryByText('Milky cake')).toBeNull();
    });
});
