import Platforms from "../enums/Platforms.ts";

export function displayPlatform(platform: number) {
    return Platforms.ToEnum(platform);
}