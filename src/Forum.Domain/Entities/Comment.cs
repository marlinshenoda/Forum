using System.ComponentModel.DataAnnotations;

namespace Forum.Domain.Entities
{
    /// <summary>
    /// Represents a user-generated comment associated with a post, supporting replies and soft deletion.
    /// Supports hierarchical comment threads through parent and reply relationships. Soft deletion
    /// is indicated by the IsDeleted property.
    /// </summary>
    public class Comment
    {
        public Guid CommentId { get; set; }
        [Required]
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid PostId { get; set; }
        public Post Post { get; set; } = null!;
        public Guid UserId { get; set; }        
        public Guid? ParentCommentId { get; set; }
        public Comment? ParentComment { get; set; }
        public ICollection<Comment> Replies { get; set; } = new List<Comment>();
        public bool IsDeleted { get; set; }
        public string? DeletedBy { get; set; }
    }
}
