using Forum.Application.Features.DisccussionThread.DTOs;
using MediatR;

namespace Forum.Application.Features.DisccussionThread.Queries.List;

/// <summary>
/// Query to list discussion threads, optionally filtered by category ID
/// </summary>
public record ListDiscussionThreadsQuery(Guid? CategoryId = null) : IRequest<List<DiscussionThreadDto>>;