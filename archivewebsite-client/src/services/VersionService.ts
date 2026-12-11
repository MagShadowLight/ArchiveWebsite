import type {Guid} from "../types/Guid.ts";
import type SoftwareVersion from "../models/SoftwareVersion.ts";
import type {DownloadPayload} from "../models/DownloadPayload.ts";
import {api} from "../config/api.ts";

export default class VersionService {
    static async GetAll(): Promise<SoftwareVersion[]> {
        const { data } = await api.get("/version");
        return data;
    }
    static async GetById(id: Guid): Promise<SoftwareVersion> {
        const { data } = await api.get(`/version/${id}`);
        return data;
    }
    static async GetRecent(count: number = 5): Promise<SoftwareVersion[]> {
        const versions = await VersionService.GetAll();
        return versions
            .sort((a, b) =>
                new Date(b.releaseDate).getTime() -
                new Date(a.releaseDate).getTime()
            )
            .slice(0, count);
    }
    static async DownloadReleaseNote(id: Guid, filepath: string[]): Promise<DownloadPayload> {
        const filename = filepath.at(filepath.length - 1);
        if (!filename)
            throw new Error(`${filename} is invalid!`);
        const {data: blob} = await api.get(`/version/download/${id}`,
            {params: {type: "releasenote"}, responseType: "blob"}
        );
        if (blob.size === 0)
            throw new Error(`Release note is empty`);
        return {blob, filename};
    }
}