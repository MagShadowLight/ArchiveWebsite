class Platforms {
    public ToEnum(index: number): string {
        switch (index) {
            case 0:
                return "Windows";
            case 1:
                return "Linux";
            case 2:
                return "MacOS";
            case 3:
                return "Android";
            case 4:
                return "IOS";
            case 5:
                return "Source";
            default:
                return "Unknown";
        }
    }
}
export default new Platforms;