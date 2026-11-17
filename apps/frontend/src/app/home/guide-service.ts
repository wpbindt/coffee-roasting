import { inject } from '@angular/core';
import { BackendApiClient, GetGuide } from '../../generated/backend-api';

const EMPTY_ROASTER = '00000000-0000-0000-0000-000000000000';

export abstract class GuideService {
  abstract guideUrl(): Promise<string>;
}

export class BackendGuideService extends GuideService {
  private readonly api = inject(BackendApiClient);

  override async guideUrl(): Promise<string> {
    return (await this.api.getGuide(EMPTY_ROASTER, new GetGuide())).guide.url;
  }
}
