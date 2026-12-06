import { describe, expect, it, beforeEach } from 'vitest';
import { RoastsService } from './roasts-service';
import { AddRoast, AddRoastResponse, BackendApiClient, GetRoasts, GetRoastsResponse, RoastDTO } from '../../generated/backend-api';

describe('RoastsService', () => {
  let backend: BackendApiClient;
  let savedRoasts: RoastDTO[];

  const roasterId = '9f01a248-39e2-44dd-ad0f-5972bfcd1dfd';
  const beanId = 'd3a1b0c6-6b1f-4f1e-9a3e-1f1c2b9d7e55';

  beforeEach(() => {
    backend = new BackendApiClient();
    savedRoasts = [];

    async function addRoast(x_Tenant_Id: string, body: AddRoast): Promise<AddRoastResponse> {
      savedRoasts.push(new RoastDTO({
        id: `roast-${savedRoasts.length + 1}`,
        duration: body.duration,
        heat: body.heat,
        roastedAt: new Date(),
        beanId: body.beanId,
      }));
      return new AddRoastResponse();
    }

    async function getRoasts(x_Tenant_Id: string, body: GetRoasts): Promise<GetRoastsResponse> {
      return new GetRoastsResponse({ roasts: savedRoasts });
    }

    backend.addRoast = addRoast;
    backend.getRoasts = getRoasts;
  });

  it('records the bean that was roasted', async () => {
    const service = new RoastsService(backend);

    await service.record(roasterId, '10:00', 5, beanId);

    const roasts = await service.roastsOf(roasterId);
    expect(roasts).toEqual([{ id: 'roast-1', duration: '10:00', heat: 5, beanId }]);
  });

  it('records a roast without a bean', async () => {
    const service = new RoastsService(backend);

    await service.record(roasterId, '10:00', 5, '');

    const roasts = await service.roastsOf(roasterId);
    expect(roasts).toEqual([{ id: 'roast-1', duration: '10:00', heat: 5, beanId: undefined }]);
  });
});
