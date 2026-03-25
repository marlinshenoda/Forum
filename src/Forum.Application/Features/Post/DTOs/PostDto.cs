namespace Forum.Application.Features.Post.DTOs;

/// <summary>
/// Data transfer object representing a post
/// </summary>
public record PostDto(
    Guid PostId,
    string Content,
    DateTime CreatedAt,
    Guid ThreadId,
    Guid UserId,
    string UserName,
    int CommentCount,
    bool IsDeleted,
    string? DeletedBy,
    int UpVotes = 0,
    int DownVotes = 0,
    int? CurrentUserVote = null)
{
    public int Score => UpVotes - DownVotes;
}
