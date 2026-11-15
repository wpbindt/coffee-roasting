import { inject } from '@angular/core';
import { BackendApiClient, NewRoast } from '../../generated/backend-api';

export interface Roast {
  id: string;
  duration: string;
  heat: number;
}

export abstract class RoastsService {
  abstract roastsOf(roasterId: number): Promise<Roast[]>;

  abstract record(roasterId: number, duration: string, heat: number): Promise<void>;
}

export class BackendRoastsService extends RoastsService {
  private readonly api = inject(BackendApiClient);

  override async roastsOf(roasterId: number): Promise<Roast[]> {
    const roasts = await this.api.getRoasts(roasterId);

    return roasts.map((roast) => ({
      id: roast.id,
      duration: fromWireDuration(roast.duration),
      heat: roast.heat,
    }));
  }

  override async record(roasterId: number, duration: string, heat: number): Promise<void> {
    const roast = new NewRoast();
    roast.duration = toWireDuration(duration);
    roast.heat = heat;

    await this.api.addRoast(roasterId, roast);
  }
}

function toWireDuration(duration: string): string {
  return `00:${duration}`;
}

function fromWireDuration(duration: string): string {
  const [, minutes, seconds] = duration.split(':');
  return `${minutes}:${seconds}`;
}
