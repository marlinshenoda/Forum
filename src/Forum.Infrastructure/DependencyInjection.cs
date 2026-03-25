
using Microsoft.Extensions.DependencyInjection;
using Forum.Application.Interfaces;
using Forum.Infrastructure.Repositories;

namespace Forum.Infrastructure
{
    public static class DependencyInjection
    {
        /// <summary>
        /// Registers infrastructure layer services and repositories in the dependency injection container.
        /// </summary>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IDiscussionThreadRepository, DiscussionThreadRepository>();
            services.AddScoped<IPostRepository, PostRepository>();
            services.AddScoped<ICommentRepository, CommentRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IVoteRepository, VoteRepository>();

            return services;
        }
    }
}