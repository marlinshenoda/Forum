using Forum.Domain.Entities;

namespace Forum.Application.Interfaces;

/// <summary>
/// Defines methods for managing post votes and retrieving vote data in the repository.
/// </summary>
public interface IVoteRepository
{
    Task<PostVote?> GetPostVoteAsync(Guid userId, Guid postId, CancellationToken ct = default);
    Task AddPostVoteAsync(PostVote vote, CancellationToken ct = default);
    void RemovePostVote(PostVote vote);
    Task<Dictionary<Guid, (int UpVotes, int DownVotes)>> GetPostVoteCountsAsync(IEnumerable<Guid> postIds, CancellationToken ct = default);
    Task<Dictionary<Guid, int>> GetUserPostVotesAsync(Guid userId, IEnumerable<Guid> postIds, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}