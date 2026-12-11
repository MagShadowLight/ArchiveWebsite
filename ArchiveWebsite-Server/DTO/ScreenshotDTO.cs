namespace ArchiveWebsite_Server.DTO;

public record ScreenshotDTO(
    Guid Id,
    Guid SoftwareId,
    string Path,
    string Alt);