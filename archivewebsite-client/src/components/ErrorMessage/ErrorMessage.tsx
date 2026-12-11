interface ErrorMessageProps {
    error?: string | null
    className?: string
    role?: string
}

export default function ErrorMessage({error, className = "text-start text-danger", role}: ErrorMessageProps) {
    return (
        <>
            {error ? <div className={className} role={role}>{error}</div> : null}
        </>
    )
}