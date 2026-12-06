import { describe, expect, it } from 'vitest';
import { render, screen } from '@testing-library/angular';
import { userEvent } from '@testing-library/user-event'

import { Modal } from './modal';


describe('modal', () => {
  it('gets rendered closed', async () => {
    await render(
      `<modal><ng-template>hi</ng-template></modal>`,
      { imports: [ Modal ] },
    );

    const content = screen.queryByText('hi')

    expect(content).toBe(null);
  });

  it('is able to be opened by clients', async () => {
    await render(
      `<modal #m="modal"><ng-template>hi</ng-template></modal><button (click)="m.open()">open modal</button>`,
      { imports: [ Modal ] },
    );

    const button = await screen.findByText('open modal');
    await userEvent.click(button);

    screen.findByText('hi');
  });

  it('is able to be closed by clients', async () => {
    await render(
      `<modal #m="modal"><ng-template>hi</ng-template></modal>
      <button (click)="m.open()">open modal</button>
      <button (click)="m.close()">close modal</button>
      `,
      { imports: [ Modal ] },
    );
    const openButton = await screen.findByText('open modal');
    await userEvent.click(openButton);

    const closeButton = await screen.findByText('close modal');
    await userEvent.click(closeButton);

    const content = screen.queryByText('hi')
    expect(content).toBe(null);
  });

  it('destroys contents when closed', async () => {
    await render(
      `<modal #m="modal"><ng-template><input type="text"/></ng-template></modal>
      <button (click)="m.open()">open modal</button>
      <button (click)="m.close()">close modal</button>
      `,
      { imports: [ Modal ] },
    );
    const openButton = await screen.findByText('open modal');
    await userEvent.click(openButton);

    await userEvent.type(await screen.findByRole('textbox'), 'hi');

    const closeButton = await screen.findByText('close modal');
    await userEvent.click(closeButton);

    await userEvent.click(openButton);

    const input = await screen.findByRole('textbox') as HTMLInputElement;
    expect(input.value).toBe('');
  });
});
