export function getRowClassName(index: number) {
    return index % 2 === 0 ? "row-even" : "row-odd";
}