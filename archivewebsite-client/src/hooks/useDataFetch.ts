import {useEffect, useState} from "react";
import {delay} from "../utils/delay.ts";

function useDataFetch<T>(fetchFunction: () => Promise<T>): {
    data: T | null;
    error: string | null;
    isLoading: boolean;
    refetch: () => any;
} {
    const [data, setData] = useState<T | null>(null);
    const [error, setError] = useState<string | null>(null);
    const [isLoading, setIsLoading] = useState<boolean>(true);
    const [trigger, setTrigger] = useState<boolean>(false);

    const refetch = () => setTrigger(t => !t);

    useEffect(() => {
        setData(null);
        setIsLoading(true);
        setError(null);

        delay(2000).then(() => {
            fetchFunction()
                .then(result => {
                    setData(result);
                    setIsLoading(false);
                })
                .catch(error => {
                    setError(error.message);
                    setIsLoading(false);
                })
        })


    }, [trigger])

    return {
        data,
        error,
        isLoading,
        refetch
    };
}

export default useDataFetch;