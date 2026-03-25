using Forum.Application.Features.Comment.DTOs;
using MediatR;

namespace Forum.Application.Features.Comment.Queries.List;

/// <summary>
/// Query to list comments, optionally filtered by post ID
/// </summary>
public record ListCommentQuery(Guid? PostId = null) : IRequest<List<CommentDto>>;