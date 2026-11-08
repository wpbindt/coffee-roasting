import {
  ApplicationConfig,
  provideBrowserGlobalErrorListeners,
} from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { getBackendUrl } from './backend-url';
import { BackendApiClient } from '../generated/backend-api';
import { BackendGuideService, GuideService } from './home/guide-service';
import { BackendRoastsService, RoastsService } from './roasts/roasts-service';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    { provide: BackendApiClient, useFactory: () => new BackendApiClient(getBackendUrl()) },
    { provide: GuideService, useClass: BackendGuideService },
    { provide: RoastsService, useClass: BackendRoastsService },
  ],
};
