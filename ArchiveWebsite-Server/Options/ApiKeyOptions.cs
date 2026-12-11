namespace ArchiveWebsite_Server.Options;

public record ApiKeyOptions
{
    public Guid Key { get; init; }
};