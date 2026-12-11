namespace ArchiveWebsite_Server.DTO;

public record CategoryDTO(Guid Id,
    string Name,
    string Description,
    string BackgroundColor,
    string TextColor,
    Guid? ParentCategoryId);