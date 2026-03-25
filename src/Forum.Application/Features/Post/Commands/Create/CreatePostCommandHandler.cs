using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Post.Commands.Create;

/// <summary>
/// Handles the creation of a new post
/// </summary>
public class CreatePostCommandHandler(IPostRepository repository) : IRequestHandler<CreatePostCommand, Guid>
{
    /// <summary>
    /// Creates a new post and saves it to the repository
    /// </summary>
    /// <param name="cmd">The create post command</param>
    /// <param name="ct">Cancellation token</param>
    public async Task<Guid> Handle(CreatePostCommand cmd, CancellationToken ct)
    {
        var post = new Domain.Entities.Post
        {
            Content = cmd.Content,
            ThreadId = cmd.ThreadId,
            UserId = cmd.UserId,
            CreatedAt = DateTime.UtcNow
        };
        
        await repository.AddAsync(post, ct);
        
        await repository.SaveChangesAsync(ct);
        
        return post.PostId;
    }
}