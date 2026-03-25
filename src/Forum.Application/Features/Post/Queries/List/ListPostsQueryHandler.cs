using Forum.Application.Features.Post.DTOs;
using Forum.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Forum.Application.Features.Post.Queries.List;

/// <summary>
/// Handles fetching all posts for a specific discussion thread
/// </summary>
public class ListPostsQueryHandler(IPostRepository repository, IUserRepository userRepository, IVoteRepository voteRepository) : IRequestHandler<ListPostsQuery, List<PostDto>>
{
    /// <summary>
    /// Returns all posts in the specified thread, ordered by creation date, with resolved usernames and vote counts
    /// </summary>
    public async Task<List<PostDto>> Handle(ListPostsQuery request, CancellationToken ct)
    {
        var posts = await repository.Query()
            .Where(p => p.ThreadId == request.ThreadId)
            .OrderBy(p => p.CreatedAt)
            .Select(p => new
            {
                p.PostId,
                p.Content,
                p.CreatedAt,
                p.ThreadId,
                p.UserId,
                CommentCount = p.Comments.Count,
                p.IsDeleted,
                p.DeletedBy
            })
            .ToListAsync(ct);
        
        var postIds = posts.Select(p => p.PostId).ToList();
        var userNames = await userRepository.GetUserNamesByIdAsync(posts.Select(p => p.UserId), ct);
        var voteCounts = await voteRepository.GetPostVoteCountsAsync(postIds, ct);
        var userVotes = request.CurrentUserId.HasValue
            ? await voteRepository.GetUserPostVotesAsync(request.CurrentUserId.Value, postIds, ct)
            : new Dictionary<Guid, int>();
        
        return posts.Select(p =>
        {
            voteCounts.TryGetValue(p.PostId, out var counts);
            return new PostDto(
            p.PostId,
            p.Content,
            p.CreatedAt,
            p.ThreadId,
            p.UserId,
            userNames.GetValueOrDefault(p.UserId, ""),
            p.CommentCount,
            p.IsDeleted,
            p.DeletedBy,
            counts.UpVotes,
            counts.DownVotes,
            userVotes.TryGetValue(p.PostId, out var v) ? v : null);
        }).ToList();
    }

}

/// <summary>
/// Handles fetching all posts for a specific user's history
/// </summary>
public class ListPostsByUserQueryHandler(
IPostRepository repository,
IUserRepository userRepository,
IVoteRepository voteRepository)
: IRequestHandler<ListPostsByUserQuery, List<PostDto>>
{
    public async Task<List<PostDto>> Handle(ListPostsByUserQuery request, CancellationToken ct)
    {
        var posts = await repository.Query()
            .Where(p => p.UserId == request.UserId)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new
            {
                p.PostId,
                p.Content,
                p.CreatedAt,
                p.ThreadId,
                p.UserId,
                CommentCount = p.Comments.Count,
                p.IsDeleted,
                p.DeletedBy
            })
            .ToListAsync(ct);

        var postIds = posts.Select(p => p.PostId).ToList();

        var userNames = await userRepository.GetUserNamesByIdAsync(posts.Select(p => p.UserId), ct);

        var voteCounts = await voteRepository.GetPostVoteCountsAsync(postIds, ct);

        return posts.Select(p =>
        {
            voteCounts.TryGetValue(p.PostId, out var counts);

            return new PostDto(
                p.PostId,
                p.Content,
                p.CreatedAt,
                p.ThreadId,
                p.UserId,
                userNames.GetValueOrDefault(p.UserId, ""),
                p.CommentCount,
                p.IsDeleted,
                p.DeletedBy,
                counts.UpVotes,
                counts.DownVotes,
                null
            );
        }).ToList();
    }
}
