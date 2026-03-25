namespace Forum.Domain.Entities;

public class PostVote
{
    public Guid VoteId { get; set; }
    public Guid UserId { get; set; }
    public Guid PostId { get; set; }
    public int Value { get; set; }
}