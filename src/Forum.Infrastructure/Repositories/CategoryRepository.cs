using Forum.Application.Interfaces;
using Forum.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Forum.Infrastructure.Repositories
{
    /// <summary>
    /// Repository for Category entities
    /// </summary>
    public class CategoryRepository(ForumDbContext context) : Repository<Category>(context), ICategoryRepository
    {
        /// Checks whether a category with the specified name already exists.
        public async Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default)
            => await _context.Categories.AnyAsync(c => c.Name.ToLower() == name.ToLower(), ct);

        /// Retrieves a category by its unique identifier.
        public override async Task<Category?> GetByIdAsync(Guid catId, CancellationToken ct = default) 
            => await _context.Categories.FindAsync([catId], ct);
    }
}
