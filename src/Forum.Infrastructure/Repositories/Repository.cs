using Forum.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Forum.Infrastructure.Repositories
{
    /// Generic base repository providing common CRUD operations
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ForumDbContext _context;

        protected readonly DbSet<T> _dbSet;

        public Repository(ForumDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default) => await _dbSet.FindAsync([id], ct);
        
        public async Task<List<T>> GetAllAsync(CancellationToken ct = default) => await _dbSet.ToListAsync(ct);

        public async Task AddAsync(T entity, CancellationToken ct = default) => await _dbSet.AddAsync(entity, ct);

        public void Remove(T entity) => _dbSet.Remove(entity);

        public async Task SaveChangesAsync(CancellationToken ct = default) => await _context.SaveChangesAsync(ct);
    }
}
