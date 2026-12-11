import type {Guid} from "../types/Guid.ts";
import type Software from "./Software.ts";

export default interface Screenshot {
    id: Guid;
    softwareId: Guid;
    software: Software;
    path: string;
    altText: string;
}