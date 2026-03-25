using Forum.Application.Features.Comment.Queries.List;
using Forum.Application.Features.Comment.Queries.Get;
using Forum.Application.Features.Comment.Commands.Create;
using Forum.Application.Features.Comment.Commands.Update;
using Forum.Application.Features.Comment.Commands.Delete;
using MediatR;
using System.Security.Claims;

namespace Forum.Web.Endpoints;

/// <summary>
/// Provides extension methods for mapping comment-related API endpoints to a WebApplication instance.
/// Includes endpoints for listing, retrieving, creating, updating, and deleting comments. Endpoints
/// require appropriate authorization where necessary.
/// </summary>
public static class CommentEndpoints
{
    /// <summary>
    /// Maps endpoints for managing forum comments, including listing, retrieving, creating, updating, and deleting
    /// comments.
    /// Requires authorization for creating, updating, and deleting comments. Endpoints are grouped
    /// under '/forum.web/comments' and tagged as 'Comments'.
    /// </summary>
    /// <param name="app">The web application to which the comment endpoints are added.</param>
    public static void MapCommentEndpoints(this WebApplication app)
    {
        // Creates a route group so all endpoints share the same prefix and tag.
        // WithTags("Comments") organises them under one section in Swagger UI.
        var group = app.MapGroup("/forum.web/comments").WithTags("Comments");

        // GET
        // Returns comments, optionally filtered to a specific post.
        // Public - No authentication required.
        group.MapGet("/", async (Guid? postId, IMediator mediator) =>
        {
            var comments = await mediator.Send(new ListCommentQuery(postId));
            return Results.Ok(comments);
        });

        // GET
        // Returns a single comment by its GUID primary key.
        // Public - No authentication required.
        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var comment = await mediator.Send(new GetCommentQuery(id));
            return comment is not null ? Results.Ok(comment) : Results.NotFound();
        });

        // POST
        // Creates a new comment on a post, optionally as a reply to another comment.
        // Requires any authenticated user.
        group.MapPost("/", async (CreateCommentCommand cmd, IMediator mediator) =>
        {
            var id = await mediator.Send(cmd);
            return Results.Created($"/forum.web/comments/{id}", new { id });
        }).RequireAuthorization();

        // PUT
        // Updates a comment's text content.
        // Requires authentication; ownership or Admin role enforced in the Forum.Application layer.
        group.MapPut("/{id:guid}", async (Guid id, UpdateCommentRequest req,
        ClaimsPrincipal user, IMediator mediator) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = user.IsInRole("Admin");

            var cmd = new UpdateCommentCommand(id, req.Content, userId, isAdmin);
            await mediator.Send(cmd);
            return Results.NoContent();
        }).RequireAuthorization();

        // DELETE
        // Deletes a comment 
        // NOTE: No longer in use, soft delete is enabled on all comments.
        group.MapDelete("/{id:guid}", async (Guid id, ClaimsPrincipal user, IMediator mediator) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = user.IsInRole("Admin");

            await mediator.Send(new DeleteCommentCommand(id, userId, isAdmin));
            return Results.NoContent();
        }).RequireAuthorization();
    }
    
    /// <summary>
    /// DTO for PUT /forum.web/comments/{id}.
    /// Only exposes the fields the client is permitted to change.
    /// The caller's identity is sourced from the JWT, not this record.
    /// </summary>
    /// <param name="Content"> The updated text content of the comment. </param>
    public record UpdateCommentRequest(string Content);
}