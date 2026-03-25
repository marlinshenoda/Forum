using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.DisccussionThread.Commands.Update;

/// <summary>
/// Handles updating the title and status of an existing discussion thread
/// </summary>
public class UpdateDiscussionThreadCommandHandler(IDiscussionThreadRepository repository) : IRequestHandler<UpdateDiscussionThreadCommand>
{
    /// <summary>
    /// Updates the thread title and status, verifying ownership or admin rights
    /// </summary>
    /// <param name="cmd">The update discussion thread command</param>
    /// <param name="ct">Cancellation token</param>
    public async Task Handle(UpdateDiscussionThreadCommand cmd, CancellationToken ct)
    {
        var thread = await repository.GetByIdAsync(cmd.ThreadId, ct);
        
        if (thread == null)
            throw new KeyNotFoundException($"Thread with id {cmd.ThreadId} does not exist.");
        
        if (thread.UserId != cmd.RequestingUserId && !cmd.IsAdmin)
            throw new UnauthorizedAccessException("You can only edit your own threads.");
        
        thread.Title = cmd.Title;
        thread.Status = cmd.Status;
        
        await repository.SaveChangesAsync(ct);
    }
}