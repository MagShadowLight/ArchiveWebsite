import type {Guid} from "../types/Guid.ts";
import type Software from "./Software.ts";
import type VersionFile from "./VersionFile.ts";

export default interface SoftwareVersion {
    id: Guid;
    versionNumber: string;
    releaseNote: string;
    releaseNotePath: string;
    releaseDate: Date;
    createdAt: Date;
    softwareId: Guid;
    software: Software;
    files: VersionFile[];
}