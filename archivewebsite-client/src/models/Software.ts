import type {Guid} from "../types/Guid.ts";
import type SoftwareVersion from "./SoftwareVersion.ts";
import type Screenshot from "./Screenshot.ts";
import type SoftwareCategory from "./SoftwareCategory.ts";

export default interface Software {
    id: Guid;
    name: string;
    slug: string;
    shortDescription: string;
    description: string;
    sourceCodeUrl: string;
    license: string;
    createdAt: Date;
    updatedAt: Date;
    versions: SoftwareVersion[];
    screenshot: Screenshot;
    softwareCategories: SoftwareCategory[];
}