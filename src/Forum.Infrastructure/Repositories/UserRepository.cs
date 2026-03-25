using Forum.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Forum.Infrastructure.Repositories
{
    public class UserRepository(ForumDbContext context) : IUserRepository 
    {
        /// <summary>
        /// Retrieves a mapping of user IDs to usernames for the given set of user IDs
        /// </summary>
        public async Task<Dictionary<Guid, string>> GetUserNamesByIdAsync(IEnumerable<Guid> userIds, CancellationToken ct = default)
        {
            var ids = userIds.Distinct().ToList();

            return await context.Users.Where(u => ids.Contains(u.Id))
                                      .ToDictionaryAsync(u => u.Id, u => u.UserName ?? "", ct);
        }
    }
}
