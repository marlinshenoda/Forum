using System.Security.Claims;
using Forum.Application.Features.DisccussionThread.Commands.Create;
using Forum.Application.Features.DisccussionThread.Commands.Update;
using Forum.Application.Features.DisccussionThread.Commands.Delete;
using Forum.Application.Features.DisccussionThread.Queries.Get;
using Forum.Application.Features.DisccussionThread.Queries.List;
using MediatR;
using Forum.Domain.Entities;

namespace Forum.Web.Endpoints;

/// <summary>
/// Provides extension methods for mapping discussion thread-related endpoints to a web application.
/// Includes endpoints for listing, retrieving, creating, updating, and deleting discussion threads.
/// Endpoints require appropriate authorization where necessary.
/// </summary>
public static class ThreadEndpoints
{
    /// <summary>
    /// Maps endpoints for managing discussion threads, including listing, retrieving, creating, updating, and deleting
    /// threads.
    /// All endpoints are grouped under '/forum.web/threads' and require authorization for creating,
    /// updating, and deleting threads.
    /// </summary>
    /// <param name="app">The WebApplication to configure with discussion thread endpoints.</param>
    public static void MapDiscussionThreadEndpoints(this WebApplication app)
    {
        // Creates a route group so all endpoints share the same prefix and tag.
        // WithTags("Threads") organises them under one section in Swagger UI.
        var group = app.MapGroup("/forum.web/threads").WithTags("Threads");

        // GET
        // Returns all threads, optionally filtered to a single category.
        // Public - No authentication required.
        group.MapGet("/", async (Guid? catId, IMediator mediator) =>
        {
            var threads = await mediator.Send(new ListDiscussionThreadsQuery(catId));
            return Results.Ok(threads);
        });

        // GET
        // Returns a single thread by its GUID primary key.
        // Public - No authentication required.
        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var thread = await mediator.Send(new GetDiscussionThreadQuery(id));

            return thread != null ? Results.Ok(thread) : Results.NotFound();
        });

        // POST
        // Creates a new thread inside a category.
        // Requires any authenticated user.
        group.MapPost("/", async (CreateDiscussionThreadCommand cmd, IMediator mediator) =>
        {
            var id = await mediator.Send(cmd);
            return Results.Created($"/forum.web/threads/{id}", new { id });
        }).RequireAuthorization(); // Any user may create a thread

        // PUT
        // Updates a thread's title and/or status
        // Requires authentication; ownership or Admin role enforced in the Forum.Application layer.
        group.MapPut("/{id:guid}", async (Guid id, UpdateThreadRequest req, ClaimsPrincipal user, IMediator mediator) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = user.IsInRole("Admin");

            var cmd = new UpdateDiscussionThreadCommand(id, req.Title, req.Status, userId, isAdmin);
            await mediator.Send(cmd);
            return Results.NoContent();
        }).RequireAuthorization();

        // DELETE
        // Deletes a thread and all its posts/comments
        // Requires authentication; ownership or Admin role.
        group.MapDelete("/{id:guid}", async (Guid id, ClaimsPrincipal user, IMediator mediator) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = user.IsInRole("Admin");

            await mediator.Send(new DeleteDiscussionThreadCommand(id, userId, isAdmin));
            return Results.NoContent();
        }).RequireAuthorization();
    }

    /// <summary>
    /// DTO for PUT /forum.web/threads/{id}.
    /// A record used exclusively for JSON deserialization from
    /// the request body.
    /// </summary>
    /// <param name="Title"> The new title for the thread. </param>
    /// <param name="Status"> The new status for the thread. </param>
    public record UpdateThreadRequest(string Title, Status Status);
}