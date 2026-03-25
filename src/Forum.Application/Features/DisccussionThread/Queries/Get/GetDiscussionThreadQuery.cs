using Forum.Application.Features.DisccussionThread.DTOs;
using MediatR;

namespace Forum.Application.Features.DisccussionThread.Queries.Get;

/// <summary>
/// Query to retrieve a single discussion thread by its ID
/// </summary>
public record GetDiscussionThreadQuery(Guid ThreadId) : IRequest<DiscussionThreadDto?>;