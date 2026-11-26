import { describe, it } from 'vitest';
import { render } from '@testing-library/angular';

import { BeansList } from './beans-list';

describe('beans-list', () => {
    it('renders', async () => {
        await render(BeansList)
    });
});