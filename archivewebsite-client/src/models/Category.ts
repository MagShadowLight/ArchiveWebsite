import type {Guid} from "../types/Guid.ts";
import type SoftwareCategory from "./SoftwareCategory.ts";

export default interface Category {
    id: Guid;
    name: string;
    description: string;
    parentCategoryId: Guid;
    backgroundColor: string;
    textColor: string;
    parentCategory: Category;
    softwareCategories: SoftwareCategory[];
}