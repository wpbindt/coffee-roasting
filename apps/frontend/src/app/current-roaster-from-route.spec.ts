import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/angular';
import { createMock } from '@testing-library/angular/vitest-utils';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';

import { App } from './app';
import { routes } from './app.routes';
import { BeansService } from './beans/beans-service';
import { RoastsService } from './roasts/roasts-service';
import { RoastersService } from './roasters/roasters-service';

describe('current roaster from route', () => {
  let mockBeansService: BeansService;
  let mockRoastsService: RoastsService;
  let mockRoastersService: RoastersService;

  beforeEach(() => {
    mockBeansService = createMock(BeansService);
    mockRoastsService = createMock(RoastsService);
    mockRoastersService = createMock(RoastersService);

    mockBeansService.getBeans = vi.fn(async () => []);
    mockRoastsService.roastsOf = vi.fn(async () => []);
    mockRoastersService.getRoasters = vi.fn(async () => []);
  });

  async function renderAppAt(url: string): Promise<void> {
    await render(App, {
      providers: [
        provideRouter(routes),
        { provide: BeansService, useValue: mockBeansService },
        { provide: RoastsService, useValue: mockRoastsService },
        { provide: RoastersService, useValue: mockRoastersService },
      ],
    });
    await TestBed.inject(Router).navigateByUrl(url);
  }

  it('hands the routed component the roaster from the url', async () => {
    await renderAppAt('/roasters/322b5fed-932d-4fdc-982c-6f1b4355da78/beans');

    await screen.findByText('Beans');
    expect(mockBeansService.getBeans).toHaveBeenCalledWith(
      '322b5fed-932d-4fdc-982c-6f1b4355da78',
    );
  });

  it('hands it to every routed component, not just one', async () => {
    await renderAppAt('/roasters/65ef9064-384e-47a3-869c-9485f8d00b17/roasts');

    expect(mockRoastsService.roastsOf).toHaveBeenCalledWith(
      '65ef9064-384e-47a3-869c-9485f8d00b17',
    );
  });

  it('re-reads the url on later navigations', async () => {
    await renderAppAt('/roasters/322b5fed-932d-4fdc-982c-6f1b4355da78/beans');
    await TestBed.inject(Router).navigateByUrl(
      '/roasters/65ef9064-384e-47a3-869c-9485f8d00b17/roasts',
    );

    expect(mockRoastsService.roastsOf).toHaveBeenCalledWith(
      '65ef9064-384e-47a3-869c-9485f8d00b17',
    );
  });
});
