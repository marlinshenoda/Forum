using System.ComponentModel.DataAnnotations;

namespace Forum.Domain.Entities
{
    /// <summary>
    /// Represents a discussion thread containing posts within a specific category.
    /// Includes metadata such as title, status, creation date, associated category, and user
    /// information.
    /// </summary>
    public class DiscussionThread
    {
        public Guid ThreadId { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; } = string.Empty;
        public Status Status { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public Guid UserId { get; set; }        
        public ICollection<Post> Posts { get; set; } = new List<Post>();
    }

    /// <summary>
    /// Defines the possible lifecycle states of a DiscussionThread.
    /// </summary>
    public enum Status
    {
        Open,
        Closed,
        Archived
    }
}
