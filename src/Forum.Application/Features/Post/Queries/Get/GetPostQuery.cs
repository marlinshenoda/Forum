using Forum.Application.Features.Post.DTOs;
using MediatR;

namespace Forum.Application.Features.Post.Queries.Get;

/// <summary>
/// Query to retrieve a single post by its ID
/// </summary>
public record GetPostQuery(Guid PostId) : IRequest<PostDto?>;
