import './LoadingSpinner.css'

export default function LoadingSpinner() {
    return (
        <div className={"text-center retro-spinner m-2"}>
            <div className="spinner-border spinner-custom spinner-border-sm" role="status">
                <span className="visually-hidden">Loading...</span>
            </div>
        </div>
    )
}