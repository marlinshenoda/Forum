using MediatR;

namespace Forum.Application.Features.DisccussionThread.Commands.Delete;

/// <summary>
/// Command to delete a discussion thread
/// </summary>
public record DeleteDiscussionThreadCommand(Guid ThreadId, Guid RequestingUserId, bool IsAdmin) : IRequest;