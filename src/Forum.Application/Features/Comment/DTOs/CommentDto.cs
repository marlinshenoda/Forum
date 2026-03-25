namespace Forum.Application.Features.Comment.DTOs;

/// <summary>
/// Data transfer object representing a comment
/// </summary>
public record CommentDto(Guid CommentId, string Content, DateTime CreatedAt, Guid PostId, Guid UserId, string UserName, Guid? ParentCommentId, bool IsDeleted, string? DeletedBy);