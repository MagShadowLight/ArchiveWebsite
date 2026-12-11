using ArchiveWebsite_Server.Context;
using ArchiveWebsite_Server.Interfaces;
using ArchiveWebsite_Server.Models;
using Microsoft.EntityFrameworkCore;

namespace ArchiveWebsite_Server.Repositories;

public class SoftwareRepository : ArchiveRepository<Software>, ISoftwareRepository
{
    public SoftwareRepository(ArchiveDBContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Software>> GetAllWithIncludesAsync()
    {
        return await _dbSet
            .Include(s => s.Versions)
                .ThenInclude(v => v.Files)
            .Include(s => s.Screenshot)
            .Include(s => s.SoftwareCategories)
                .ThenInclude(sc => sc.Category)
            .ToListAsync();
    }

    public async Task<Software?> GetByIdWithIncludesAsync(Guid id)
    {
        return await _dbSet
            .Include(s => s.Versions)
                .ThenInclude(v => v.Files)
            .Include(s => s.Screenshot)
            .Include(s => s.SoftwareCategories)
                .ThenInclude(sc => sc.Category)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Software?> GetBySlugWithIncludesAsync(string slug)
    {
        return await _dbSet
            .Include(s => s.Versions)
                .ThenInclude(v => v.Files)
            .Include(s => s.Screenshot)
            .Include(s => s.SoftwareCategories)
                .ThenInclude(sc => sc.Category)
            .FirstOrDefaultAsync(s => s.Slug == slug);
    }
}