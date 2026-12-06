import { describe, expect, it } from 'vitest';
import { render, screen } from '@testing-library/angular';
import { userEvent } from '@testing-library/user-event'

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

  it('is able to be opened by clients', async () => {
    await render(
      `<modal #m="modal">hi</modal><button (click)="m.open()">open modal</button>`,
      { imports: [ Modal ] },
    );

    const button = await screen.findByText('open modal');
    await userEvent.click(button);

    const content = screen.findByText('hi');
  });
});
