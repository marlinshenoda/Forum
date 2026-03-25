using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Post.Commands.Delete;

/// <summary>
/// Handles the soft-deletion of a post
/// </summary>
public class DeletePostCommandHandler(IPostRepository repository) : IRequestHandler<DeletePostCommand>
{
    /// <summary>
    /// Soft-deletes the specified post, verifying ownership or admin rights
    /// </summary>
    /// <param name="cmd">The delete post command</param>
    /// <param name="ct">Cancellation token</param>
    public async Task Handle(DeletePostCommand cmd, CancellationToken ct)
    {
        var post = await repository.GetByIdAsync(cmd.PostId, ct);
        if (post == null)
            throw new KeyNotFoundException($"Post with id {cmd.PostId} does not exist.");
        
        if (post.UserId != cmd.RequestingUserId && !cmd.IsAdmin)
            throw new UnauthorizedAccessException("You can only delete your own posts.");
        
        post.IsDeleted = true;
        post.DeletedBy = cmd.IsAdmin ? "Admin" : "User";
        post.Content = $"Deleted by {post.DeletedBy}";
        
        await repository.SaveChangesAsync(ct);
    }
}