import { Injectable } from '@angular/core';
import { BackendApiClient, GetRoasters } from '@coffee-roasting/roasting-api';

export interface Roaster {
  id: string;
  name: string;
}

const noRoaster = '00000000-0000-0000-0000-000000000000';

@Injectable({ providedIn: 'root' })
export class RoastersService {
  constructor(private readonly api: BackendApiClient) {}

  async getRoasters(): Promise<Roaster[]> {
    const response = await this.api.getRoasters(noRoaster, new GetRoasters());

    return response.roasters.map((roaster) => ({
      id: roaster.id,
      name: roaster.name,
    }));
  }
}
