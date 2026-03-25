using System.Security.Claims;
using Forum.Application.Features.Post.Commands.Create;
using Forum.Application.Features.Post.Commands.Delete;
using Forum.Application.Features.Post.Commands.Update;
using Forum.Application.Features.Post.Queries.Get;
using Forum.Application.Features.Post.Queries.List;
using MediatR;

namespace Forum.Web.Endpoints;

/// <summary>
/// Provides extension methods for mapping post-related endpoints to a WebApplication.
/// Includes endpoints for listing, retrieving, creating, updating, and deleting forum posts. Endpoints
/// requiring modification or deletion of posts enforce authorization.
/// </summary>
public static class PostEndpoints
{
    /// <summary>
    /// Maps endpoints for managing forum posts, including retrieval, creation, updating, and deletion, to the
    /// application's request pipeline.
    /// Requires authorization for creating, updating, and deleting posts.
    /// </summary>
    /// <param name="app">The WebApplication to which the post endpoints are mapped.</param>
    public static void MapPostEndpoints(this WebApplication app)
    {
        // Creates a route group so all endpoints share the same prefix and tag.
        // WithTags("Posts") organises them under one section in Swagger UI. 
        var group = app.MapGroup("/forum.web/posts").WithTags("Posts");

        // GET
        // Returns all posts belonging to a specific thread.
        // Public - No authentication required. Passes userId if authenticated to show current user vote.
        group.MapGet("/", async (Guid threadId, ClaimsPrincipal user, IMediator mediator) =>
        {
            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? userId = userIdClaim != null ? Guid.Parse(userIdClaim) : null;
            var posts = await mediator.Send(new ListPostsQuery(threadId, userId));
            return Results.Ok(posts);
        });

        // GET
        // Returns a single post by its GUID primary key
        // Public - No authentication required.
        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var post = await mediator.Send(new GetPostQuery(id));
            return post != null ? Results.Ok(post) : Results.NotFound();
        });

        // GET
        // Returns all posts created by a specific user
        group.MapGet("/user/{userId:guid}", async (Guid userId, IMediator mediator) =>
        {
            var posts = await mediator.Send(new ListPostsByUserQuery(userId));
            return Results.Ok(posts);
        });

        // POST
        // Creates a new post in a thread.
        // Requires any authenticated user.
        group.MapPost("/", async (CreatePostCommand cmd, IMediator mediator) =>
        {
            var id = await mediator.Send(cmd);
            return Results.Created($"/forum.web/posts/{id}", new { id });
        }).RequireAuthorization();
        
        // PUT
        // Updates a post's content.
        // Requires authentication; ownership or Admin role enforced in the Forum.Application layer.
        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdatePostRequest req,
            ClaimsPrincipal user,
            IMediator mediator) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var isAdmin = user.IsInRole("Admin");
            
            var cmd = new UpdatePostCommand(id, req.content, userId, isAdmin);
            await mediator.Send(cmd);
            return Results.NoContent();
        }).RequireAuthorization();

        // DELETE
        // Deletes a post
        // NOTE: No longer in use, soft delete is enabled on all posts.
        group.MapDelete("/{id:guid}", async (
            Guid id,
            ClaimsPrincipal user,
            IMediator mediator) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = user.IsInRole("Admin");

            await mediator.Send(new DeletePostCommand(id, userId, isAdmin));
            return Results.NoContent();
        }).RequireAuthorization();

    }
}

/// <summary>
/// DTO for PUT /forum.web/posts/{id}.
/// Contains only the fields the client is allowed to update.
/// UserId and ownership data come from the JWT, not from this record.
/// </summary>
/// <param name="content"> The updated text contnet of the post. </param>
public record UpdatePostRequest(string content);