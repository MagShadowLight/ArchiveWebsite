import {api} from "../config/api.ts";

export default class CategoryService {
    static async GetAll() {
        const { data } = await api.get("/category");
        return data;
    }
    static async GetById(id: number) {
        const { data } = await api.get(`/category/${id}`);
        return data;
    }
}
