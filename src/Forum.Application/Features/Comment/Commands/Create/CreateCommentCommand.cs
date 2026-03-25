using MediatR;

namespace Forum.Application.Features.Comment.Commands.Create;

/// <summary>
/// Command to create a new comment on a post
/// </summary>
public record CreateCommentCommand(string Content, Guid PostId, Guid UserId, Guid? ParentCommentId) : IRequest<Guid>;