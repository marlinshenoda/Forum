using Forum.Application.Interfaces;
using Forum.Domain.Entities;
using MediatR;

namespace Forum.Application.Features.DisccussionThread.Commands.Create;

/// <summary>
/// Handles the creation of a new discussion thread
/// </summary>
public class CreateDiscussionThreadCommandHandler(IDiscussionThreadRepository repository) : IRequestHandler<CreateDiscussionThreadCommand, Guid>
{
    /// <summary>
    /// Creates and saves a new discussion thread with Open status
    /// </summary>
    /// <param name="cmd">The create discussion thread command</param>
    /// <param name="ct">Cancellation token</param>
    public async Task<Guid> Handle(CreateDiscussionThreadCommand cmd, CancellationToken ct)
    {
        var thread = new DiscussionThread
        {
            Title = cmd.Title,
            CategoryId = cmd.CategoryId,
            UserId = cmd.UserId,
            Status = Status.Open,
            CreatedAt = DateTime.UtcNow
        };
        
        await repository.AddAsync(thread, ct);
        
        await repository.SaveChangesAsync(ct);

        return thread.ThreadId;
    }
}