using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Comment.Commands.Delete;

/// <summary>
/// Handles the soft-deletion of a comment
/// </summary>
public class DeleteCommentCommandHandler(ICommentRepository repository) : IRequestHandler<DeleteCommentCommand>
{
    /// <summary>
    /// Soft-deletes the specified comment, verifying ownership or admin rights
    /// </summary>
    /// <param name="cmd">The delete comment command</param>
    /// <param name="ct">Cancellation token</param>
    public async Task Handle(DeleteCommentCommand cmd, CancellationToken ct)
    {
        var comment = await repository.GetByIdAsync(cmd.CommentId, ct);
        if (comment == null)
            throw new KeyNotFoundException($"Comment with id {cmd.CommentId} does not exist.");

        // Only the comment owner or an admin may delete the comment
        if (comment.UserId != cmd.RequestingUserId && !cmd.IsAdmin)
            throw new UnauthorizedAccessException("You can only delete your own comments.");

        comment.IsDeleted = true;
        comment.DeletedBy = cmd.IsAdmin ? "Admin" : "User";
        comment.Content = $"Deleted by {comment.DeletedBy}";

        await repository.SaveChangesAsync(ct);
    }
}