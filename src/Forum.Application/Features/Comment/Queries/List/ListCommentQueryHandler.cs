using Forum.Application.Features.Comment.DTOs;
using Forum.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Forum.Application.Features.Comment.Queries.List;

/// <summary>
/// Handles fetching a list of comments, with optional post filtering
/// </summary>
public class ListCommentQueryHandler(ICommentRepository repository, IUserRepository userRepository) : IRequestHandler<ListCommentQuery, List<CommentDto>>
{
    /// <summary>
    /// Returns all comments, filtered by PostId if provided, with resolved usernames
    /// </summary>
    /// <param name="request">The list comment query</param>
    /// <param name="ct">Cancellation token</param>
    public async Task<List<CommentDto>> Handle(ListCommentQuery request, CancellationToken ct)
    {
        var query = repository.Query();
        
        if (request.PostId.HasValue)
            query = query.Where(c => c.PostId == request.PostId.Value);
        
        var comments = await query
            .OrderBy(c => c.CreatedAt)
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
            .ToListAsync(ct);
        
        var userNames = await userRepository.GetUserNamesByIdAsync(comments.Select(c => c.UserId), ct);
        
        return comments.Select(c => new CommentDto(
            c.CommentId,
            c.Content,
            c.CreatedAt,
            c.PostId,
            c.UserId,
            userNames.GetValueOrDefault(c.UserId, ""),
            c.ParentCommentId,
            c.IsDeleted,
            c.DeletedBy)).ToList();
        
    }

}

