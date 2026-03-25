using MediatR;

namespace Forum.Application.Features.Comment.Commands.Delete;

/// <summary>
/// Command to soft-delete a comment
/// </summary>
public record DeleteCommentCommand(Guid CommentId, Guid RequestingUserId, bool IsAdmin) : IRequest;