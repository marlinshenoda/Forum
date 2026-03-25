using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Comment.Commands.Update;

/// <summary>
/// Handles updating the content of an existing comment
/// </summary>
public class UpdateCommentCommandHandler(ICommentRepository repository) : IRequest<UpdateCommentCommand>
{
    /// <summary>
    /// Updates the comment content, verifying ownership or admin rights
    /// </summary>
    /// <param name="cmd">The update comment command</param>
    /// <param name="ct">Cancellation token</param>
    public async Task Handle(UpdateCommentCommand cmd, CancellationToken ct)
    {
        var comment = await repository.GetByIdAsync(cmd.CommentId, ct);
        if (comment == null)
            throw new KeyNotFoundException($"Comment with id {cmd.CommentId} does not exist.");

        // Only the comment owner or an admin may edit the comment
        if (comment.UserId != cmd.RequestingUserId && !cmd.IsAdmin)
            throw new UnauthorizedAccessException("You can only edit your own comments.");
        
        comment.Content = cmd.Content;
        
        await repository.SaveChangesAsync(ct);
    }
}