using MediatR;

namespace Forum.Application.Features.Post.Commands.Create;

/// <summary>
/// Command to create a new post in a discussion thread
/// </summary>
public record CreatePostCommand(string Content, Guid ThreadId, Guid UserId) : IRequest<Guid>;