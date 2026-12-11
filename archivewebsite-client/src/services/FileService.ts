import type {Guid} from "../types/Guid.ts";
import type {DownloadPayload} from "../models/DownloadPayload.ts";
import {api} from "../config/api.ts";

export default class FileService {
    static async DownloadFile(id: Guid, filepath: string[]): Promise<DownloadPayload> {
        const filename = filepath.at(filepath.length - 1);
        if (!filename)
            throw new Error(`${filename} is invalid!`);
        const {data: blob} = await api.get(`/file/download/${id}`, {responseType: "blob"});
        if (blob.size === 0)
            throw new Error(`File is empty`);
        return {blob, filename};
    }
    static async DownloadChecksum(id: Guid, filepath: string[]): Promise<DownloadPayload> {
        const filename = filepath.at(filepath.length - 1);
        if (!filename)
            throw new Error(`${filename} is invalid!`);
        const {data: blob} = await api.get(`/file/download/${id}`, {params: {type: "checksum"}, responseType: "blob"});
        if (blob.size === 0)
            throw new Error(`Checksum is empty`);
        return {blob, filename};
    }
}