import type {Guid} from "../types/Guid.ts";
import type Software from "./Software.ts";
import type Category from "./Category.ts";

export default interface SoftwareCategory {
    softwareId: Guid;
    categoryId: Guid;
    software: Software;
    category: Category;
}