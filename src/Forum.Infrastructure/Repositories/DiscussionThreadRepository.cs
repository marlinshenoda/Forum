using Forum.Domain.Entities;
using Forum.Application.Interfaces;

namespace Forum.Infrastructure.Repositories
{
    /// <summary>
    /// Repository for DiscussionThread entities
    /// </summary>
    public class DiscussionThreadRepository(ForumDbContext context) : Repository<DiscussionThread>(context), IDiscussionThreadRepository
    {
        /// Retrieves a Thread by its unique identifier.
        public override async Task<DiscussionThread?> GetByIdAsync(Guid threadId, CancellationToken ct = default)
            => await _context.DiscussionThreads.FindAsync(threadId, ct);

        /// Returns a queryable collection of all discussion threads for advanced filtering
        public IQueryable<DiscussionThread> Query() => _context.DiscussionThreads.AsQueryable();
    }
}
