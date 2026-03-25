using MediatR;

namespace Forum.Application.Features.Comment.Commands.Update;

/// <summary>
/// Command to update the content of an existing comment
/// </summary>
public record UpdateCommentCommand(Guid CommentId, string Content, Guid RequestingUserId, bool IsAdmin) : IRequest;