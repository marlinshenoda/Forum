using Forum.Application.Features.Post.DTOs;
using MediatR;

namespace Forum.Application.Features.Post.Queries.List;

/// <summary>
/// Query to list all posts in a specific discussion thread
/// </summary>
public record ListPostsQuery(Guid ThreadId, Guid? CurrentUserId = null) : IRequest<List<PostDto>>;

/// <summary>
/// Query to list all posts in a specific user's history
/// </summary>
public record ListPostsByUserQuery(Guid UserId) : IRequest<List<PostDto>>;