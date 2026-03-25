using Forum.Domain.Entities;

namespace Forum.Application.Interfaces;

/// <summary>
/// Repository interface for Post entities
/// </summary>
public interface IPostRepository : IRepository<Post>
{
    /// <summary>
    /// Returns a queryable collection of all posts for advanced filtering
    /// </summary>
    IQueryable<Post> Query();
}