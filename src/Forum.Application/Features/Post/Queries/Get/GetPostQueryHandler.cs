using Forum.Application.Features.Post.DTOs;
using Forum.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Forum.Application.Features.Post.Queries.Get;

/// <summary>
/// Handles fetching a single post by its ID
/// </summary>
public class GetPostQueryHandler(IPostRepository repository, IUserRepository userRepository) : IRequestHandler<GetPostQuery, PostDto?>
{
    /// <summary>
    /// Returns the post with the specified ID, including resolved username, or null if not found
    /// </summary>
    /// <param name="request">The get post query</param>
    /// <param name="ct">Cancellation token</param>
    public async Task<PostDto?> Handle(GetPostQuery request, CancellationToken ct)
    {
        var post = await repository.Query()
            .Where(p => p.PostId == request.PostId)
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
            .FirstOrDefaultAsync(ct);
        
        if (post == null)
            return null;
        
        var userNames = await userRepository.GetUserNamesByIdAsync(new[] { post.UserId }, ct);
        
        return new PostDto(
            post.PostId,
            post.Content,
            post.CreatedAt,
            post.ThreadId,
            post.UserId,
            userNames.GetValueOrDefault(post.UserId, ""),
            post.CommentCount,
            post.IsDeleted,
            post.DeletedBy);
    }
}
