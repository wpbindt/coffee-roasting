import { Injectable } from '@angular/core';
import { BackendApiClient, GetRoasters } from '../../generated/backend-api';

export interface Roaster {
  id: string;
  name: string;
}

// Roasters are the tenants, so listing them is the one call that is not made
// on behalf of a roaster.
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
