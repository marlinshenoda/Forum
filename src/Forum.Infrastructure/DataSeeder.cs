using Bogus;
using Forum.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Forum.Infrastructure
{
    public static class DataSeeder
    {
        /// <summary>
        /// Seeds the database with initial data for development and testing.
        /// 
        /// This includes:
        /// - Applying pending database migrations
        /// - Creating default roles (User, Admin)
        /// - Creating initial users (test users and an admin)
        /// - Generating additional fake users using Bogus
        /// - Seeding forum categories
        /// - Generating discussion threads
        /// - Creating posts for each thread
        /// - Adding comments and nested replies
        /// </summary>
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ForumDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();


            await context.Database.MigrateAsync();


            if (!await roleManager.RoleExistsAsync("User"))
                await roleManager.CreateAsync(new IdentityRole<Guid> { Name = "User" });

            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole<Guid> { Name = "Admin" });

            if (!await userManager.Users.AnyAsync())
            {
                var users = new List<ApplicationUser>();

                // Create the first regular test user account.
                var user1 = new ApplicationUser
                {
                    UserName = "testuser",
                    Email = "test@forum.com",
                    CreatedAt = DateTime.UtcNow,
                    LastSeen = DateTime.UtcNow
                };

                await userManager.CreateAsync(user1, "Test123!");
                await userManager.AddToRoleAsync(user1, "User");
                users.Add(user1);

                // Create the second regular test user account.
                var user2 = new ApplicationUser
                {
                    UserName = "johndoe",
                    Email = "john@forum.com",
                    CreatedAt = DateTime.UtcNow,
                    LastSeen = DateTime.UtcNow
                };

                await userManager.CreateAsync(user2, "John123!");
                await userManager.AddToRoleAsync(user2, "User");
                users.Add(user2);

                //fake Data from Bogus
                var userFaker = new Faker<ApplicationUser>("en")
                    .RuleFor(u => u.UserName, f => f.Internet.UserName())
                    .RuleFor(u => u.Email, (f, u) => f.Internet.Email(u.UserName))
                    .RuleFor(u => u.CreatedAt, f => f.Date.Past(1).ToUniversalTime())
                    .RuleFor(u => u.LastSeen, f => f.Date.Recent(10).ToUniversalTime());

                // skapa 30 users
                for (int i = 0; i < 30; i++)
                {
                    var user = userFaker.Generate();

                    var result = await userManager.CreateAsync(user, "Test123!");

                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, "User");
                        users.Add(user);
                    }
                }

                // skapa en admin också
                var admin = new ApplicationUser
                {
                    UserName = "admin",
                    Email = "admin@forum.com",
                    CreatedAt = DateTime.UtcNow,
                    LastSeen = DateTime.UtcNow
                };

                await userManager.CreateAsync(admin, "Admin123!");
                await userManager.AddToRoleAsync(admin, "Admin");
                await userManager.AddToRoleAsync(admin, "User");

                users.Add(admin);
            }
            if (!await context.Categories.AnyAsync())
            {
                var users = await userManager.Users.ToListAsync();

                // -------------------------
                // Categories
                // -------------------------
                var categories = new List<Category>
{
    new() { Name = "Hobby",    Description = "Leisure activities, crafts, and hobby projects" },
    new() { Name = "Sport",    Description = "Everything about sports, training, and health" },
    new() { Name = "Politics", Description = "Political debates and social issues" },
    new() { Name = "Economy",  Description = "Discussions about the economy, investments, and finance" },
    new() { Name = "Gaming",   Description = "Stuck in a game or just want to talk about games? This is the place." }
};

                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();

                // -------------------------
                // Threads
                // -------------------------
                var threadFaker = new Faker<DiscussionThread>("en")
                    .RuleFor(t => t.Title, f => f.Lorem.Sentence(5))
                    .RuleFor(t => t.Status, f => f.PickRandom<Status>())
                    .RuleFor(t => t.CreatedAt, f => f.Date.Past(1).ToUniversalTime())
                    .RuleFor(t => t.UserId, f => f.PickRandom(users).Id)
                    .RuleFor(t => t.CategoryId, f => f.PickRandom(categories).CategoryId);

                var threads = threadFaker.Generate(120);

                context.DiscussionThreads.AddRange(threads);
                await context.SaveChangesAsync();

                // -------------------------
                // Posts
                // -------------------------
                var postFaker = new Faker<Post>("en")
                    .RuleFor(p => p.Content, f => f.Lorem.Paragraph())
                    .RuleFor(p => p.CreatedAt, f => f.Date.Recent(60).ToUniversalTime())
                    .RuleFor(p => p.UserId, f => f.PickRandom(users).Id);

                var posts = new List<Post>();

                foreach (var thread in threads)
                {
                    var count = Random.Shared.Next(5, 20);

                    for (int i = 0; i < count; i++)
                    {
                        var post = postFaker.Generate();
                        post.ThreadId = thread.ThreadId;

                        posts.Add(post);
                    }
                }

                context.Posts.AddRange(posts);
                await context.SaveChangesAsync();

                // -------------------------
                // Comments
                // -------------------------
                var commentFaker = new Faker<Comment>("en")
                    .RuleFor(c => c.Content, f => f.Lorem.Sentence())
                    .RuleFor(c => c.CreatedAt, f => f.Date.Recent(30).ToUniversalTime())
                    .RuleFor(c => c.UserId, f => f.PickRandom(users).Id);

                var comments = new List<Comment>();

                foreach (var post in posts)
                {
                    var count = Random.Shared.Next(0, 6);

                    for (int i = 0; i < count; i++)
                    {
                        var comment = commentFaker.Generate();
                        comment.PostId = post.PostId;

                        comments.Add(comment);
                    }
                }

                context.Comments.AddRange(comments);
                await context.SaveChangesAsync();

                // -------------------------
                // Replies (ParentCommentId)
                // -------------------------
                var replies = new List<Comment>();

                foreach (var parent in comments.Take(50))
                {
                    if (Random.Shared.Next(0, 2) == 0)
                        continue;

                    var reply = commentFaker.Generate();
                    reply.PostId = parent.PostId;
                    reply.ParentCommentId = parent.CommentId;

                    replies.Add(reply);
                }

                context.Comments.AddRange(replies);
                await context.SaveChangesAsync();
            }


        }
    }
}
