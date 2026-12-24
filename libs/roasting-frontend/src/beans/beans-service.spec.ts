import { describe, expect, it, beforeEach } from 'vitest';
import { BeansService } from './beans-service';
import { AddBean, AddBeanResponse, BackendApiClient, BeanDTO, GetBeans, GetBeansResponse } from '@coffee-roasting/roasting-api';

describe('BeansService', () => {
  let backend: BackendApiClient;
  let expectedBeans: BeanDTO[];

  beforeEach(() => {
        backend = new BackendApiClient();
        expectedBeans = [];

        async function addBean(x_Tenant_Id: string, body: AddBean): Promise<AddBeanResponse> {
            expectedBeans.push(new BeanDTO({
                id: `bean-${expectedBeans.length + 1}`,
                name: body.beanName,
                variety: body.variety,
                process: body.process,
                origin: body.origin,
            }));
            return new AddBeanResponse();
        }

        async function getBeans(x_Tenant_Id: string, body: GetBeans): Promise<GetBeansResponse> {
            return new GetBeansResponse({ beans: expectedBeans });
        }

        backend.getBeans = getBeans;
        backend.addBean = addBean;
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

  it('returns 1 beans', async () => {
    const service = new BeansService(backend);
    const roasterId = '9f01a248-39e2-44dd-ad0f-5972bfcd1dfd';

    await service.addBean(roasterId, 'Milky cake');

    const response = await service.getBeans(roasterId);
    expect(response).toEqual([{ id: 'bean-1', name: 'Milky cake' }]);
  });
});
