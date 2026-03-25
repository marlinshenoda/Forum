using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Comment.Commands.Create;

/// <summary>
/// Handles the creation of a new comment
/// </summary>
public class CreateCommentCommandHandler(ICommentRepository repository) : IRequestHandler<CreateCommentCommand, Guid>
{
    /// <summary>
    /// Creates a new comment and saves it to the repository
    /// </summary>
    /// <param name="cmd">The create comment command</param>
    /// <param name="ct">Cancellation token</param>
    public async Task<Guid> Handle(CreateCommentCommand cmd, CancellationToken ct)
    {
        var comment = new Domain.Entities.Comment
        {
            Content = cmd.Content,
            PostId = cmd.PostId,
            UserId = cmd.UserId,
            ParentCommentId = cmd.ParentCommentId
        };
        
        await repository.AddAsync(comment, ct);
        
        await repository.SaveChangesAsync(ct);
        
        return comment.CommentId;
    }
}