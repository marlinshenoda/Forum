using MediatR;

namespace Forum.Application.Features.Post.Commands.Delete;

/// <summary>
/// Command to soft-delete a post
/// </summary>
public record DeletePostCommand(Guid PostId, Guid RequestingUserId, bool IsAdmin) : IRequest;