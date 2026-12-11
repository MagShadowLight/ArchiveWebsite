using ArchiveWebsite_Server.Models;

namespace ArchiveWebsite_Server.Interfaces;

public interface IVersionRepository : IArchiveRepository<SoftwareVersion>
{
    Task<IEnumerable<SoftwareVersion>> GetAllWithIncludesAsync();
    Task<SoftwareVersion?> GetByIdWithIncludesAsync(Guid id);
}