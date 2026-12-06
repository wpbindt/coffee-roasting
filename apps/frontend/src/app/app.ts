import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { Roaster, RoastersService } from './roasters/roasters-service';

@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterOutlet],
  templateUrl: './app.html',
})
export class App {
  protected readonly roasters = signal<Roaster[]>([]);
  protected readonly selectedRoasterId = signal('');

  constructor() {
    inject(RoastersService)
      .getRoasters()
      .then((roasters) => {
        this.roasters.set(roasters);
        // The browser preselects the first option, so the links have to agree.
        this.selectRoaster(roasters[0]?.id ?? '');
      });
  }

  protected selectRoaster(roasterId: string) {
    this.selectedRoasterId.set(roasterId);
  }
}
