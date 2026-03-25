using System.ComponentModel.DataAnnotations;

namespace Forum.Domain.Entities
{
    /// <summary>
    /// Represents a post within a discussion thread, including content, author, timestamps, and related comments.
    /// Soft deletion is indicated by the IsDeleted property.
    /// </summary>
    public class Post
    {
        public Guid PostId { get; set; }

        [Required, MaxLength(5000)]
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid ThreadId { get; set; }
        public DiscussionThread DiscussionThreads { get; set; } = null!;
        public Guid UserId { get; set; }        
        public ICollection <Comment> Comments { get; set; } = new List<Comment>();
        public bool IsDeleted { get; set; }
        public string? DeletedBy { get; set; }
    }
}
