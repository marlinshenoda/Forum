using Forum.Domain.Entities;

namespace Forum.Application.Interfaces;
/// <summary>
/// Repository interface for DiscussionThread entities
/// </summary>
public interface IDiscussionThreadRepository : IRepository<DiscussionThread>
{
    /// <summary>
    /// Returns a queryable collection of all discussion threads for advanced filtering
    /// </summary>
    IQueryable<DiscussionThread> Query();
}