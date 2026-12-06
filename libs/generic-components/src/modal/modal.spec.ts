import { describe, expect, it } from 'vitest';
import { render, screen } from '@testing-library/angular';

import { Modal } from './modal';


describe('modal', () => {
  it('gets rendered closed', async () => {
  await render(
    `<modal>hi</modal>`,
    { imports: [ Modal ] },
  );

    const content = screen.queryByText('hi')

    expect(content).toBe(null);
  });
});
