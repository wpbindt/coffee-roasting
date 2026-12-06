import { Injectable } from '@angular/core';
import { BackendApiClient, GetGuide } from '@coffee-roasting/roasting-api';

const EMPTY_ROASTER = '00000000-0000-0000-0000-000000000000';

@Injectable({ providedIn: 'root' })
export class GuideService {
  constructor(private readonly api: BackendApiClient) { }

  async guideUrl(): Promise<string> {
    return (await this.api.getGuide(EMPTY_ROASTER, new GetGuide())).guide.url;
  }
}
