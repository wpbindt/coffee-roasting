import { describe, expect, it } from 'vitest';
import { render, screen } from '@testing-library/angular';

import { Button } from './button';


describe('button', () => {
  it('is a button with the content it was given', async () => {
    await render(
      `<button kind="primary">Add bean</button>`,
      { imports: [ Button ] },
    );

    await screen.findByRole('button', { name: 'Add bean' });
  });

  it('fills primary buttons in', async () => {
    await render(
      `<button kind="primary">Save bean</button>`,
      { imports: [ Button ] },
    );

    const button = await screen.findByRole('button', { name: 'Save bean' });

    expect(button.className).toContain('bg-accent');
  });

  it('outlines secondary buttons instead of filling them in', async () => {
    await render(
      `<button kind="secondary">Cancel</button>`,
      { imports: [ Button ] },
    );

    const button = await screen.findByRole('button', { name: 'Cancel' });

    expect(button.className).toContain('border');
    expect(button.className).not.toContain('bg-accent');
  });

  it('keeps the classes its client put on it', async () => {
    await render(
      `<button kind="primary" class="mt-5">Add bean</button>`,
      { imports: [ Button ] },
    );

    const button = await screen.findByRole('button', { name: 'Add bean' });

    expect(button.className).toContain('mt-5');
    expect(button.className).toContain('bg-accent');
  });
});
