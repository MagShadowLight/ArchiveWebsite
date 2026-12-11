using ArchiveWebsite_Server.Enums;

namespace ArchiveWebsite_Server.DTO;

public record VersionFileDTO(
    Guid Id,
    string FileName,
    string FilePath,
    long FileSize,
    string CheckSumPath,
    Platform Platform,
    Guid SoftwareVersionId);