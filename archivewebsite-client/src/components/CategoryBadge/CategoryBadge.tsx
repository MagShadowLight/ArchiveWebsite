interface CategoryBadgeProps {
    name: string;
    backgroundColor: string;
    textColor: string;
    marginClass?: string;
    borderRadius?: string;
    border?: string;
}

export default function CategoryBadge({
    name,
    backgroundColor,
    textColor,
    marginClass = "me-2",
    borderRadius = "0",
    border = "3px solid #1C081C",
    }: CategoryBadgeProps) {
    return (
            <span className={`${marginClass} d-inline-block ps-1 pe-1`}
              style={{
                backgroundColor,
                color: textColor,
                borderRadius: borderRadius,
                border: border}}>{name}
            </span>
    );
}