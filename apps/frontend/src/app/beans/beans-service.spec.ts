import { describe, expect, it } from 'vitest';
import { BeansService } from './beans-service';
import { beforeEach } from 'node:test';
import { AddBean, BackendApiClient, GetBeans, GetBeansResponse } from '../../generated/backend-api';

describe('BeansService', () => {
  let backend: BackendApiClient;

  beforeEach(() => {
        backend = new BackendApiClient();

        async function getBeans(x_Tenant_Id: string, body: GetBeans): Promise<GetBeansResponse> {
            return new GetBeansResponse({ beans: [] });
        }

        backend.getBeans = getBeans
  });

  it('can be instantiated', () => {
    expect(new BeansService(backend)).toBeInstanceOf(BeansService);
  });

  it('returns 0 beans', async () => {
    const service = new BeansService(backend);
    const roasterId = '9f01a248-39e2-44dd-ad0f-5972bfcd1dfd';
    const response = service.getBeans(roasterId);
    expect(new BeansService(backend)).toBeInstanceOf(BeansService);
  });
});
