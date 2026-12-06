import { InjectionToken, Signal } from '@angular/core';

export const CURRENT_ROASTER = new InjectionToken<Signal<string>>(
  'current roaster',
);
