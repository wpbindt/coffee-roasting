import { Injectable } from '@angular/core';
import { AddRoast, BackendApiClient, GetRoasts } from '../../generated/backend-api';

export interface Roast {
  id: string;
  duration: string;
  heat: number;
  beanId: string | undefined;
}

@Injectable({ providedIn: 'root' })
export class RoastsService {
  constructor(private readonly api: BackendApiClient) {}

  async roastsOf(roasterId: string): Promise<Roast[]> {
    const response = await this.api.getRoasts(roasterId, new GetRoasts());

    return response.roasts.map((roast) => ({
      id: roast.id,
      duration: fromWireDuration(roast.duration),
      heat: roast.heat,
      beanId: roast.beanId,
    }));
  }

  async record(roasterId: string, duration: string, heat: number, beanId: string): Promise<void> {
    const roast = new AddRoast();
    roast.duration = toWireDuration(duration);
    roast.heat = heat;
    roast.beanId = beanId === '' ? undefined : beanId;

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
