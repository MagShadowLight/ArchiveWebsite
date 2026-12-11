namespace ArchiveWebsite_Server.Interfaces;

public interface IArchiveRepository<T> where T : class
{
    public Task<IEnumerable<T>> GetAllAsync();
    public Task<T?> GetByIdAsync(object id);
    public void Update(T entity);
    public Task AddAsync(T entity);
    public void Delete(T entity);
    public Task<bool> Exists(object id);
    public Task SaveChangesAsync();
}