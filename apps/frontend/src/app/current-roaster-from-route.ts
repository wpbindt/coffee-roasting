import { Directive, Signal, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRouteSnapshot, Router } from '@angular/router';
import { CURRENT_ROASTER } from '@coffee-roasting/roasting-frontend';

@Directive({
  selector: 'router-outlet[currentRoaster]',
  providers: [{ provide: CURRENT_ROASTER, useFactory: roasterIdFromUrl }],
})
export class CurrentRoasterFromRoute {}

function roasterIdFromUrl(): Signal<string> {
  const router = inject(Router);
  const routerEvent = toSignal(router.events, { initialValue: null });

  return computed(() => {
    routerEvent();
    return findParam(router.routerState.snapshot.root, 'roasterId');
  });
}

function findParam(root: ActivatedRouteSnapshot, name: string): string {
  let route: ActivatedRouteSnapshot | null = root;
  while (route) {
    const value = route.paramMap.get(name);
    if (value !== null) return value;
    route = route.firstChild;
  }
  return '';
}
