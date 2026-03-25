using Forum.Domain.Entities;
using Forum.Application.Interfaces;

namespace Forum.Infrastructure.Repositories
{
    /// <summary>
    /// Repository for Post entities
    /// </summary>
    public class PostRepository(ForumDbContext context) : Repository<Post>(context), IPostRepository
    {
        /// Retrieves a Post by its unique identifier.
        public override async Task<Post?> GetByIdAsync(Guid postId, CancellationToken ct = default)
            => await _context.Posts.FindAsync([postId], ct);

        /// Returns a queryable collection of all posts for advanced filtering
        public IQueryable<Post> Query() => _context.Posts.AsQueryable();
    }
    
}
