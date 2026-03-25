using Forum.Domain.Entities;
using Forum.Application.Interfaces;

namespace Forum.Infrastructure.Repositories
{
    /// <summary>
    /// Repository for Comment entities
    /// </summary>
    public class CommentRepository(ForumDbContext context) : Repository<Comment>(context), ICommentRepository
    {
        /// Retrieves a comment by its unique identifier.
        public override async Task<Comment?> GetByIdAsync(Guid comId, CancellationToken ct = default) => await _context.Comments.FindAsync([comId], ct);

        /// Returns a queryable collection of comments for advanced filtering.
        public IQueryable<Comment> Query() => _context.Comments.AsQueryable();
    }
}
