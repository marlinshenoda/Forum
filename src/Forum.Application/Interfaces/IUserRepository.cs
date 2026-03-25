namespace Forum.Application.Interfaces;

public interface IUserRepository
{
    /// <summary>
    /// Retrieves a mapping of user IDs to usernames for the given set of user IDs
    /// </summary>
    Task<Dictionary<Guid, string>> GetUserNamesByIdAsync(IEnumerable<Guid> userIds, CancellationToken ct = default);
}