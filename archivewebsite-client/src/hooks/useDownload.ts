import type {DownloadPayload} from "../models/DownloadPayload.ts";
import {useCallback, useEffect, useRef, useState} from "react";

export function useDownload(): {
    start :(key: string, fetcher: () => Promise<DownloadPayload>) => Promise<void>;
    pendingKey: string | null;
    error: string | null;
} {
    const [pendingKey, setPendingKey] = useState<string | null>(null);
    const [error, setError] = useState<string | null>(null);
    const objectUrlsRef = useRef<string[]>([]);
    const mountedRef = useRef(true);

    useEffect(() => {
        mountedRef.current = true;
        return () => {
            mountedRef.current = false;
            objectUrlsRef.current.forEach(url => URL.revokeObjectURL(url));
            objectUrlsRef.current = [];
        };
    }, []);

    const start = useCallback(async (
        key: string,
        fetcher: () => Promise<DownloadPayload>
    ): Promise<void> => {
        setPendingKey(key);
        setError(null);

        try {
            const {blob, filename} = await fetcher();
            if (!mountedRef.current)
                return;

            const url = URL.createObjectURL(blob);
            objectUrlsRef.current.push(url);

            const link = document.createElement("a");
            link.href = url;
            link.download = filename;
            link.click();
        } catch (exception) {
            setError(exception instanceof Error ? exception.message : "Failed to download file.");
        } finally {
            if (mountedRef.current) {
                setPendingKey(null);
            }
        }
    }, []);

    return {start, pendingKey, error};
}