import type Software from "../models/Software.ts";
import type {Guid} from "../types/Guid.ts";
import {api} from "../config/api.ts";


export default class SoftwareService {
    static async GetAll(): Promise<Software[]> {
        const { data } = await api.get("/software");
        return data;
    }
    static async GetById(id: Guid): Promise<Software> {
        const { data } = await api.get(`/software/${id}`);
        return data;
    }
    static async GetBySlug(slug: string): Promise<Software> {
        const { data } = await api.get(`/software/${slug}`);
        return data;
    }
    static async GetRecent(count: number = 5): Promise<Software[]> {
        const softwares = await SoftwareService.GetAll();
        return softwares
            .sort((a, b) =>
                new Date(b.createdAt).getTime() -
                new Date(a.createdAt).getTime()
            )
            .slice(0, count);
    }
}