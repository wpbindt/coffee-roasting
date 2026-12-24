import { Injectable } from "@angular/core";
import { AddBean, BackendApiClient, GetBeans } from "@coffee-roasting/roasting-api";

export interface Bean {
    id: string;
    name: string;
    variety?: string;
    process?: string;
    origin?: string;
}

@Injectable({ providedIn: 'root' })
export class BeansService {
    constructor(private readonly backendAPI: BackendApiClient) { }

    public async getBeans(roasterId: string): Promise<Bean[]> {
        return (await this.backendAPI.getBeans(roasterId, new GetBeans())).beans
            .map((bean) => ({
                id: bean.id,
                name: bean.name,
                variety: bean.variety,
                process: bean.process,
                origin: bean.origin,
            }));
    }

    public async addBean(
        roasterId: string,
        beanName: string,
        variety?: string,
        process?: string,
        origin?: string,
    ): Promise<void> {
        await this.backendAPI.addBean(roasterId, new AddBean({ beanName, variety, process, origin }));
    }
}
