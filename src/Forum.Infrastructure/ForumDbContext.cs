using Forum.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Forum.Infrastructure
{
    /// <summary>
    /// Application user entity extending ASP.NET Identity user with
    /// additional audit fields used by the forum system.
    /// </summary>
    public class ApplicationUser : IdentityUser<Guid>
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastSeen { get; set; } = DateTime.UtcNow;
    }
    /// <summary>
    /// Entity Framework database context for the forum application.
    /// Includes Identity tables and forum domain entities.
    /// </summary>
    public class ForumDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public ForumDbContext(DbContextOptions<ForumDbContext> options) : base(options) { }

        public DbSet<DiscussionThread> DiscussionThreads => Set<DiscussionThread>();
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<PostVote> PostVotes => Set<PostVote>();

        /// Configures entity relationships, keys, and constraints
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>(c =>
            {
                c.HasKey(c => c.CategoryId);

                c.Property(c => c.Name)
                        .IsRequired()
                        .HasMaxLength(250);

                c.Property(c => c.Description);
            });

            modelBuilder.Entity<DiscussionThread>(dt =>
            {
                dt.HasKey(dt => dt.ThreadId);

                dt.Property(dt => dt.Title)
                        .IsRequired()
                        .HasMaxLength(150);

                dt.HasOne<ApplicationUser>()
                        .WithMany()
                        .HasForeignKey(u => u.UserId);

                dt.HasOne(dt => dt.Category)
                        .WithMany(c => c.DiscussionThreads)
                        .HasForeignKey(c => c.CategoryId);

                dt.HasMany(dt => dt.Posts)
                        .WithOne(dt => dt.DiscussionThreads)
                        .HasForeignKey(p => p.PostId);
            });

            modelBuilder.Entity<Post>(p =>
            {
                p.HasKey(p => p.PostId);

                p.Property(p => p.Content).HasMaxLength(5000).IsRequired();  

                p.HasOne<ApplicationUser>()
                     .WithMany()
                    .HasForeignKey(p => p.UserId); ;

                p.HasOne(p => p.DiscussionThreads)
                        .WithMany(dt => dt.Posts)
                        .HasForeignKey(dt => dt.ThreadId);
            });

            modelBuilder.Entity<Comment>(co =>
            {
                co.HasKey(co => co.CommentId);

                co.Property(co => co.Content).IsRequired(); 

                co.HasOne(co => co.Post)
                        .WithMany(co => co.Comments)
                        .HasForeignKey(p => p.PostId); 

                co.HasMany(co => co.Replies)
                        .WithOne(co => co.ParentComment)
                        .HasForeignKey(co => co.ParentCommentId);

                co.HasOne<ApplicationUser>()
                   .WithMany()
                   .HasForeignKey(co => co.UserId);
            });

            modelBuilder.Entity<PostVote>(pv =>
            {
                pv.HasKey(pv => pv.VoteId);
                pv.HasIndex(pv => new { pv.UserId, pv.PostId }).IsUnique(); // one vote per user per post
                pv.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(pv => pv.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                pv.HasOne<Post>()
                    .WithMany()
                    .HasForeignKey(pv => pv.PostId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
