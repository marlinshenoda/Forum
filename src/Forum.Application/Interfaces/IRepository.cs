namespace Forum.Application.Interfaces;

/// <summary>
/// Generic base repository interface providing common CRUD operations
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    
    Task<List<T>> GetAllAsync(CancellationToken ct = default);
    
    Task AddAsync(T entity, CancellationToken ct = default);
    
    void Remove(T entity);
    
    Task SaveChangesAsync(CancellationToken ct = default);
}