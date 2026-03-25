using MediatR;

namespace Forum.Application.Features.Post.Commands.Update;

/// <summary>
/// Command to update the content of an existing post
/// </summary>
public record UpdatePostCommand(Guid PostId, string Content, Guid RequestingUserId, bool IsAdmin) : IRequest;