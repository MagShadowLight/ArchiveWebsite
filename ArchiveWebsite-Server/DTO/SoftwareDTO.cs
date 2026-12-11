namespace ArchiveWebsite_Server.DTO;

public sealed record SoftwareDTO(
    Guid Id,
    string Name,
    string Slug,
    string ShortDescription,
    string Description,
    string SourceCodeUrl,
    string License,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<SoftwareVersionDTO> Versions,
    List<CategoryDTO> Categories);