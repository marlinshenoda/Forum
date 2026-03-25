using MediatR;

namespace Forum.Application.Features.Vote.Commands;

/// <summary>
/// Represents a command to vote on a post.
/// </summary>
/// <param name="PostId">The unique identifier of the post to vote on.</param>
/// <param name="UserId">The unique identifier of the user casting the vote.</param>
/// <param name="Value">The value of the vote, such as 1 for upvote or -1 for downvote.</param>
public record VotePostCommand(Guid PostId, Guid UserId, int Value) : IRequest;