using ArchiveWebsite_Server.Models;

namespace ArchiveWebsite_Server.Interfaces;

public interface ISoftwareRepository : IArchiveRepository<Software>
{
    Task<IEnumerable<Software>> GetAllWithIncludesAsync();
    Task<Software?> GetByIdWithIncludesAsync(Guid id);
    Task<Software?> GetBySlugWithIncludesAsync(string slug);
}