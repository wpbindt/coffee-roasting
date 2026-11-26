import { describe, it, expect } from 'vitest';
import { render, screen } from '@testing-library/angular';

import { BeansList } from './beans-list';

describe('beans-list', () => {
    it('renders "Beans"', async () => {
        await render(BeansList)

        const beansTitle = await screen.getByText('Beans');
        expect(beansTitle).toBeTruthy();
    });
});