import { inject } from '@angular/core';
import { BackendApiClient, GetGuide } from '../../generated/backend-api';

export abstract class GuideService {
  abstract guideUrl(): Promise<string>;
}

export class BackendGuideService extends GuideService {
  private readonly api = inject(BackendApiClient);

  override async guideUrl(): Promise<string> {
    return (await this.api.getGuide(new GetGuide())).guide.url;
  }
}
