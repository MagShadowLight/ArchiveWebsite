using ArchiveWebsite_Server.Context;
using ArchiveWebsite_Server.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ArchiveWebsite_Server.Repositories;

public class ArchiveRepository<T> : IArchiveRepository<T> where T : class
{
    protected readonly ArchiveDBContext _context;
    protected readonly DbSet<T> _dbSet;

    public ArchiveRepository(ArchiveDBContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }
    
    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<T?> GetByIdAsync(object id)
    {
        return await _dbSet.FindAsync(new object[] { id });
    }

    public void Update(T entity)
    {
        _dbSet.Entry(entity).State = EntityState.Modified;
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }

    public async Task<bool> Exists(object id)
    {
        return await _dbSet.AnyAsync(e => EF.Property<object>(e, "Id") == id);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}