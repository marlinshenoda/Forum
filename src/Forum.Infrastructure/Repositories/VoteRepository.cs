using Forum.Application.Interfaces;
using Forum.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace Forum.Infrastructure.Repositories;

/// <summary>
/// Provides methods for managing post votes in the forum database.
/// </summary>
/// <param name="context">The database context used for accessing vote data.</param>
public class VoteRepository(ForumDbContext context) : IVoteRepository
{
    /// <summary>
    /// Retrieves the vote for a specified post by a specified user asynchronously.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <param name="postId">The unique identifier of the post.</param>
    /// <param name="ct">A cancellation token to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the post vote if found; otherwise,
    /// null.</returns>
    public async Task<PostVote?> GetPostVoteAsync(Guid userId, Guid postId, CancellationToken ct = default)
        => await context.PostVotes.FirstOrDefaultAsync(v => v.UserId == userId && v.PostId == postId, ct);

    /// <summary>
    /// Asynchronously adds a post vote to the data context.
    /// </summary>
    /// <param name="vote">The post vote entity to add.</param>
    /// <param name="ct">A cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task AddPostVoteAsync(PostVote vote, CancellationToken ct = default)
        => await context.PostVotes.AddAsync(vote, ct);
    
    /// <summary>
    /// Removes a post vote from the data context.
    /// </summary>
    /// <param name="vote">The post vote entity to remove.</param>
    public void RemovePostVote(PostVote vote)
        => context.PostVotes.Remove(vote);

    /// <summary>
    /// Retrieves upvote and downvote counts for the specified posts asynchronously.
    /// </summary>
    /// <param name="postIds">The collection of post identifiers to retrieve vote counts for.</param>
    /// <param name="ct">The cancellation token to cancel the operation.</param>
    /// <returns>A dictionary mapping each post identifier to its upvote and downvote counts.</returns>
    public async Task<Dictionary<Guid, (int UpVotes, int DownVotes)>> GetPostVoteCountsAsync(IEnumerable<Guid> postIds, CancellationToken ct = default)
    {
        var ids = postIds.ToList();
        var rows = await context.PostVotes
            .Where(v => ids.Contains(v.PostId))
            .GroupBy(v => new { v.PostId, v.Value })
            .Select(g => new { g.Key.PostId, g.Key.Value, Count = g.Count() })
            .ToListAsync(ct);
        
        var result = new Dictionary<Guid, (int UpVotes, int DownVotes)>();
        foreach (var row in rows)
        {
            result.TryGetValue(row.PostId, out var current);
            result[row.PostId] = row.Value == 1
                ? (row.Count, current.DownVotes)
                : (current.UpVotes, row.Count);
        }
        return result;
    }

    /// <summary>
    /// Retrieves a dictionary mapping post IDs to vote values for a specified user.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <param name="postIds">The collection of post IDs to retrieve votes for.</param>
    /// <param name="ct">A cancellation token to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a dictionary of post IDs and their
    /// corresponding vote values.</returns>
    public async Task<Dictionary<Guid, int>> GetUserPostVotesAsync(Guid userId, IEnumerable<Guid> postIds, CancellationToken ct = default)
    {
        var ids = postIds.ToList();
        return await context.PostVotes
            .Where(v => v.UserId == userId && ids.Contains(v.PostId))
            .ToDictionaryAsync(v => v.PostId, v => v.Value, ct);
    }
    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}