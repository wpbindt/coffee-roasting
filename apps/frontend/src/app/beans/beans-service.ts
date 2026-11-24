import { Injectable } from "@angular/core";
import { BackendApiClient } from "../../generated/backend-api";

@Injectable({ providedIn: 'root' })
export class BeansService {
    constructor(private readonly backendAPI: BackendApiClient) { }
}
