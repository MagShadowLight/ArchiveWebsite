using ArchiveWebsite_Server.Context;
using ArchiveWebsite_Server.Interfaces;
using ArchiveWebsite_Server.Models;
using Microsoft.EntityFrameworkCore;

namespace ArchiveWebsite_Server.Repositories;

public class VersionRepository : ArchiveRepository<SoftwareVersion>, IVersionRepository
{
    public VersionRepository(ArchiveDBContext context) : base(context)
    {
    }

    public async Task<IEnumerable<SoftwareVersion>> GetAllWithIncludesAsync()
    {
        return await _dbSet
            .Include(x => x.Software)
                .ThenInclude(x => x.SoftwareCategories)
                    .ThenInclude(x => x.Category)
            .Include(v => v.Files)
            .ToListAsync();
    }

    public async Task<SoftwareVersion?> GetByIdWithIncludesAsync(Guid id)
    {
        return await _dbSet
            .Include(x => x.Software)
                .ThenInclude(x => x.SoftwareCategories)
                    .ThenInclude(x => x.Category)
            .Include(v => v.Files)
            .FirstOrDefaultAsync(s => s.Id == id);
    }
}