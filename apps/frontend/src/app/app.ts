import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { Roaster, RoastersService } from './roasters/roasters-service';
import { CurrentRoasterFromRoute } from './current-roaster-from-route';

@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterOutlet, CurrentRoasterFromRoute],
  templateUrl: './app.html',
})
export class App {
  protected readonly roasters = signal<Roaster[]>([]);
  protected readonly selectedRoasterId = signal('');

  private readonly router = inject(Router);

  constructor() {
    inject(RoastersService)
      .getRoasters()
      .then((roasters) => {
        this.roasters.set(roasters);
        this.selectedRoasterId.set(roasters[0]?.id ?? '');
      });
  }

  protected selectRoaster(roasterId: string) {
    this.selectedRoasterId.set(roasterId);
    this.router.navigate(['/']);
  }
}
