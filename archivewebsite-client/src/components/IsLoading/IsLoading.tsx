import LoadingSpinner from "../LoadingSpinner/LoadingSpinner.tsx";

interface IsLoadingProps {
  loading: boolean;
  className?: string;
}

export default function IsLoading({loading, className} : IsLoadingProps) {
  return (
      <>
          {loading ? <div className={className}><LoadingSpinner /></div> : null}
      </>
  )
}