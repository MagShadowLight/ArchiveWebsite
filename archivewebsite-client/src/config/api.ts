import axios from "axios";

export const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;

export const API_ENDPOINTS = {
    category: `${API_BASE_URL}/category`,
    software: `${API_BASE_URL}/software`,
    version: `${API_BASE_URL}/version`,
    file: `${API_BASE_URL}/file`
} as const;

export const api = axios.create({
    baseURL: API_BASE_URL
});

api.interceptors.response.use(
    response => response,
    error =>{
        const status = error.response?.status;
        if (status) {
            const messages : Record<number, string> = {
                404: "Not Found",
                500: "Internal Server Error"
            }
            throw new Error(messages[status] || `HTTP ${status}`);
        }
        throw error;
    }
);