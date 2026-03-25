using Forum.Application.Interfaces;
using Forum.Domain.Entities;
using MediatR;

namespace Forum.Application.Features.Vote.Commands;

/// <summary>
/// Handles post voting commands by managing vote creation, update, and removal for posts.
/// </summary>
/// <param name="voteRepository">Repository used to access and modify post vote data.</param>
public class VotePostCommandHandler(IVoteRepository voteRepository) : IRequestHandler<VotePostCommand>
{    
    public async Task Handle(VotePostCommand request, CancellationToken ct)
    {
        var existing = await voteRepository.GetPostVoteAsync(request.UserId, request.PostId, ct);
        
        if (existing is null)
        {
            await voteRepository.AddPostVoteAsync(new PostVote
            {
                VoteId = Guid.NewGuid(),
                UserId = request.UserId,
                PostId = request.PostId,
                Value = request.Value
            }, ct);
        }
        else if (existing.Value == request.Value)
        {
            voteRepository.RemovePostVote(existing);
        }
        else
        {
            existing.Value = request.Value;
        }
        await voteRepository.SaveChangesAsync(ct);
    }
    
}