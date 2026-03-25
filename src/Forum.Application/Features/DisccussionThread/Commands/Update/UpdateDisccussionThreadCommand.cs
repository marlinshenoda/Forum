using Forum.Domain.Entities;
using MediatR;

namespace Forum.Application.Features.DisccussionThread.Commands.Update;

/// <summary>
/// Command to update the title and status of an existing discussion thread
/// </summary>
public record UpdateDiscussionThreadCommand(Guid ThreadId, string Title, Status Status, Guid RequestingUserId, bool IsAdmin) : IRequest;