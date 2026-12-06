import { Injectable } from "@angular/core";
import { AddBean, BackendApiClient, GetBeans } from "@coffee-roasting/roasting-api";

export interface Bean {
    id: string;
    name: string;
}

@Injectable({ providedIn: 'root' })
export class BeansService {
    constructor(private readonly backendAPI: BackendApiClient) { }

    public async getBeans(roasterId: string): Promise<Bean[]> {
        return (await this.backendAPI.getBeans(roasterId, new GetBeans())).beans
            .map((bean) => ({ id: bean.id, name: bean.name }));
    }

    public async addBean(roasterId: string, beanName: string): Promise<void> {
        await this.backendAPI.addBean(roasterId, new AddBean({ beanName }));
    }
}
