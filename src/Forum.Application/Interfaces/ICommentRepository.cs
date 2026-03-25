using Forum.Domain.Entities;

namespace Forum.Application.Interfaces;

/// <summary>
/// Repository interface for Comment entities
/// </summary>
public interface ICommentRepository : IRepository<Comment>
{
    /// <summary>
    /// Returns a queryable collection of all comments for advanced filtering
    /// </summary>
    IQueryable<Comment> Query();
}