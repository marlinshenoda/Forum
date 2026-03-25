using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Post.Commands.Update;

/// <summary>
/// Handles updating the content of an existing post
/// </summary>
public class UpdatePostCommandHandler(IPostRepository repository) : IRequestHandler<UpdatePostCommand>
{
    /// <summary>
    /// Updates the post content, verifying ownership or admin rights
    /// </summary>
    /// <param name="cmd">The update post command</param>
    /// <param name="ct">Cancellation token</param>
    public async Task Handle(UpdatePostCommand cmd, CancellationToken ct)
    {
        var post = await repository.GetByIdAsync(cmd.PostId, ct);
        if (post == null)
            throw new KeyNotFoundException($"Post with id {cmd.PostId} does not exist.");
        
        if (post.UserId != cmd.RequestingUserId && !cmd.IsAdmin)
            throw new UnauthorizedAccessException("You can only edit your own posts.");
        post.Content = cmd.Content;
        
        await repository.SaveChangesAsync(ct);
    }
}