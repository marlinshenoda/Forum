namespace Forum.Application.Interfaces;

/// <summary>
/// Service interface for generating JWT tokens
/// </summary>
public interface IJwtService
{
    /// <summary>
    /// Creates a signed JWT token for the specified user
    /// </summary>
    /// <param name="userId">The unique identifier of the user</param>
    /// <param name="email">The user's email address</param>
    /// <param name="userName">The user's display name</param>
    /// <param name="roles">A list of roles assigned to the user</param>
    Task<string> CreateAsync(Guid userId, string email, string userName, IList<string> roles);
}