import type {Guid} from "../types/Guid.ts";
import type SoftwareVersion from "./SoftwareVersion.ts";

export default interface VersionFile {
    id: Guid;
    fileName: string;
    filePath: string;
    fileSize: number;
    checkSumPath: string;
    platform: number;
    versionId: Guid;
    version: SoftwareVersion;
}