import {
  ApplicationConfig,
  provideBrowserGlobalErrorListeners,
} from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { getBackendUrl } from './backend-url';
import { BackendApiClient } from '@coffee-roasting/roasting-api';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    { provide: BackendApiClient, useFactory: () => new BackendApiClient(getBackendUrl()) },
  ],
};
