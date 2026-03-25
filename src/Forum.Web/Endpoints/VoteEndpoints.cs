using System.Security.Claims;
using Forum.Application.Features.Vote.Commands;
using MediatR;

namespace Forum.Web.Endpoints;

/// <summary>
/// Provides endpoints for voting on posts.
/// </summary>
public static class VoteEndpoints
{
    public static void MapVoteEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/forum.web").WithTags("Votes");
        
        group.MapPost("/posts/{id:guid}/vote", async (
            Guid id,
            VoteRequest req,
            ClaimsPrincipal user,
            IMediator mediator) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await mediator.Send(new VotePostCommand(id, userId, req.Value));
            return Results.NoContent();
        }).RequireAuthorization();
    }
}

/// <summary>
/// Request body for vote endpoints.
/// </summary>
/// <param name="Value">+1 for upvote, -1 for downvote</param>
public record VoteRequest(int Value);