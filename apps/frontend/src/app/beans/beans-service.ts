import { Injectable } from "@angular/core";
import { BackendApiClient } from "../../generated/backend-api";

@Injectable({ providedIn: 'root' })
export class BeansService {
    constructor(private readonly backendAPI: BackendApiClient) { }

    public async getBeans(roasterId: string): Promise<string[]> {
        return [];
    }
}
