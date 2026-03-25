using Forum.Domain.Entities;

namespace Forum.Application.Features.DisccussionThread.DTOs;

/// <summary>
/// Data transfer object representing a discussion thread
/// </summary>
public record DiscussionThreadDto(
    Guid ThreadId,
    string Title,
    Status Status,
    DateTime CreatedAt,
    Guid CategoryId,
    string CategoryName,
    Guid UserId,
    string UserName,
    int PostCount);