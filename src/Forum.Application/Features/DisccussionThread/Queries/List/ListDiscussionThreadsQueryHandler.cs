using Forum.Application.Features.DisccussionThread.DTOs;
using Forum.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Forum.Application.Features.DisccussionThread.Queries.List;

/// <summary>
/// Handles fetching a list of discussion threads, with optional category filtering
/// </summary>
public class ListDiscussionThreadsQueryHandler(IDiscussionThreadRepository repository, IUserRepository userRepository)
    : IRequestHandler<ListDiscussionThreadsQuery, List<DiscussionThreadDto>>
{
    /// <summary>
    /// Returns all discussion threads, filtered by CategoryId if provided, with resolved usernames
    /// </summary>
    /// <param name="request">The list discussion threads query</param>
    /// <param name="ct">Cancellation token</param>
    public async Task<List<DiscussionThreadDto>> Handle(ListDiscussionThreadsQuery request, CancellationToken ct)
    {
        var query = repository.Query();
        
        if (request.CategoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == request.CategoryId.Value);
        }
        
        var threads = await query
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new
            {
                t.ThreadId,
                t.Title,
                t.Status,
                t.CreatedAt,
                t.CategoryId,
                CategoryName = t.Category.Name,   // Resolved via EF Core JOIN
                t.UserId,
                PostCount = t.Posts.Count          // Resolved via EF Core COUNT
            })
            .ToListAsync(ct);
        
        var userNames = await userRepository.GetUserNamesByIdAsync(threads.Select(t => t.UserId), ct);
        
        return threads.Select(t => new DiscussionThreadDto(
            t.ThreadId,
            t.Title,
            t.Status,
            t.CreatedAt,
            t.CategoryId,
            t.CategoryName,
            t.UserId,
            userNames.GetValueOrDefault(t.UserId, ""),
            t.PostCount)).ToList();
    }
}