using MediatR;

namespace Forum.Application.Features.DisccussionThread.Commands.Create;

/// <summary>
/// Command to create a new discussion thread
/// </summary>
public record CreateDiscussionThreadCommand(string Title, Guid CategoryId, Guid UserId) : IRequest<Guid>;