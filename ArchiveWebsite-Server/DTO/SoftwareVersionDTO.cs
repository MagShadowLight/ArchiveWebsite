namespace ArchiveWebsite_Server.DTO;

public record SoftwareVersionDTO(Guid Id,
    string VersionNumber,
    string ReleaseNote,
    DateTime ReleaseDate);