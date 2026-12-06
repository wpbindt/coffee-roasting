import { describe, expect, it } from 'vitest';
import { render, screen } from '@testing-library/angular';

import { Modal } from './modal';


async function renderModal(
  { open, content } : { open: boolean, content: string }
) {
  await render(
    `<modal [open]="${open}" >${content}</modal>`,
    { imports: [ Modal ] },
  );
}

describe('modal', () => {
  it('renders when open', async () => {
    await renderModal({ open: true, content: 'hi' });

    await screen.findByText('hi')
  });

  it('does not render when closed', async () => {
    await renderModal({ open: false, content: 'hi' });

    const content = screen.queryByText('hi')

    expect(content).toBe(null);
  });
});
