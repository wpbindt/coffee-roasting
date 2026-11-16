import { inject } from '@angular/core';
import { AddRoast, BackendApiClient, GetRoasts } from '../../generated/backend-api';

export interface Roast {
  id: string;
  duration: string;
  heat: number;
}

export abstract class RoastsService {
  abstract roastsOf(roasterId: string): Promise<Roast[]>;

  abstract record(roasterId: string, duration: string, heat: number): Promise<void>;
}

export class BackendRoastsService extends RoastsService {
  private readonly api = inject(BackendApiClient);

  override async roastsOf(roasterId: string): Promise<Roast[]> {
    const response = await this.api.getRoasts(roasterId, new GetRoasts());

    return response.roasts.map((roast) => ({
      id: roast.id,
      duration: fromWireDuration(roast.duration),
      heat: roast.heat,
    }));
  }

  override async record(roasterId: string, duration: string, heat: number): Promise<void> {
    const roast = new AddRoast();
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
