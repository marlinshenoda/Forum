using Forum.Application.Features.Comment.DTOs;
using Forum.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Forum.Application.Features.Comment.Queries.Get;

/// <summary>
/// Handles fetching a single comment by its ID
/// </summary>
public class GetCommentQueryHandler(ICommentRepository repository, IUserRepository userRepository) : IRequestHandler<GetCommentQuery, CommentDto?>
{
    /// <summary>
    /// Returns the comment with the specified ID, including resolved username, or null if not found
    /// </summary>
    /// <param name="request">The get comment query</param>
    /// <param name="ct">Cancellation token</param>
    public async Task<CommentDto?> Handle(GetCommentQuery request, CancellationToken ct)
    {
        var comment = await repository.Query()
            .Where(c => c.CommentId == request.CommentId)
            .Select(c => new
            {
                c.CommentId,
                c.Content,
                c.CreatedAt,
                c.PostId,
                c.UserId,
                c.ParentCommentId,
                c.IsDeleted,
                c.DeletedBy
            })
            .FirstOrDefaultAsync(ct);

        if (comment == null)
            return null;

        var userNames = await userRepository.GetUserNamesByIdAsync(new[] { comment.UserId }, ct);
        
        return new CommentDto(
            comment.CommentId,
            comment.Content,
            comment.CreatedAt,
            comment.PostId,
            comment.UserId,
            userNames.GetValueOrDefault(comment.UserId, ""),
            comment.ParentCommentId,
            comment.IsDeleted,
            comment.DeletedBy);
    }
}