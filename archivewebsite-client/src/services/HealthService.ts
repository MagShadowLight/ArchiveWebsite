import {APP_VERSION} from "../config/appVersion.ts";

export interface FrontendHealth {
    status: string;
    reponseTime: number;
    build: string;
    lastChecked: string;
}

export const checkHealth = async (): Promise<FrontendHealth> => {
    const startTime = Date.now();

    return {
        status: 'Healthy',
        reponseTime: Date.now() - startTime,
        build: APP_VERSION,
        lastChecked: new Date().toISOString()
    }
};