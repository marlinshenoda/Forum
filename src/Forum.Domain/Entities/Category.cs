using System.ComponentModel.DataAnnotations;

namespace Forum.Domain.Entities
{
    /// <summary>
    /// Represents a discussion category containing related threads.
    /// </summary>
    public class Category
    {
        public Guid CategoryId { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;

        public ICollection<DiscussionThread> DiscussionThreads { get; set; } = new List<DiscussionThread>();
    }
}
