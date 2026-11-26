import { describe, expect, it, beforeEach } from 'vitest';
import { BeansService } from './beans-service';
import { BackendApiClient, GetBeans, GetBeansResponse } from '../../generated/backend-api';

describe('BeansService', () => {
  let backend: BackendApiClient;
  let expectedBeans: string[];

  beforeEach(() => {
        backend = new BackendApiClient();
        expectedBeans = [];

        async function getBeans(x_Tenant_Id: string, body: GetBeans): Promise<GetBeansResponse> {
            return new GetBeansResponse({ beans: expectedBeans });
        }

        backend.getBeans = getBeans
  });

  it('can be instantiated', () => {
    expect(new BeansService(backend)).toBeInstanceOf(BeansService);
  });

  it('returns 0 beans', async () => {
    const service = new BeansService(backend);
    const roasterId = '9f01a248-39e2-44dd-ad0f-5972bfcd1dfd';

    const response = await service.getBeans(roasterId);

    expect(response).toEqual([]);
  });

  it('returns 0 beans', async () => {
    const service = new BeansService(backend);
    expectedBeans.push('Milky cake')
    const roasterId = '9f01a248-39e2-44dd-ad0f-5972bfcd1dfd';

    const response = await service.getBeans(roasterId);

    expect(response).toEqual(['Milky cake']);
  });
});
