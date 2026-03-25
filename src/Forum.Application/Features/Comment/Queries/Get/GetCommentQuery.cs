using Forum.Application.Features.Comment.DTOs;
using MediatR;

namespace Forum.Application.Features.Comment.Queries.Get;

/// <summary>
/// Query to retrieve a single comment by its ID
/// </summary>
public record GetCommentQuery(Guid CommentId) : IRequest<CommentDto>;