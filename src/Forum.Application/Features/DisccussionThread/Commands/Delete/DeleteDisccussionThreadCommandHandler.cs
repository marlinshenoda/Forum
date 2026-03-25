using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.DisccussionThread.Commands.Delete;

/// <summary>
/// Handles the deletion of a discussion thread
/// </summary>
public class DeleteDiscussionThreadCommandHandler(IDiscussionThreadRepository repository) : IRequestHandler<DeleteDiscussionThreadCommand>
{
    /// <summary>
    /// Deletes the specified discussion thread, verifying ownership or admin rights
    /// </summary>
    /// <param name="cmd">The delete discussion thread command</param>
    /// <param name="ct">Cancellation token</param>
    public async Task Handle(DeleteDiscussionThreadCommand cmd, CancellationToken ct)
    {
        var thread = await repository.GetByIdAsync(cmd.ThreadId, ct);
        if (thread == null)
            throw new KeyNotFoundException($"Thread with id {cmd.ThreadId} does not exist.");
        
        if (thread.UserId != cmd.RequestingUserId && !cmd.IsAdmin)
            throw new UnauthorizedAccessException("You can only delete your own threads.");
        
        repository.Remove(thread);
        
        await repository.SaveChangesAsync(ct);
    }
}