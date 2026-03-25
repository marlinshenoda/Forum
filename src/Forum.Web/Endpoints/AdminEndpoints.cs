using System.Security.Claims;
using Forum.Application.Features.DisccussionThread.Commands.Update;
using Forum.Application.Features.DisccussionThread.Queries.Get;
using Forum.Domain.Entities;
using Forum.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Forum.Web.Endpoints;
/// <summary>
/// Endpoints that are all related to admin functionallity.
/// </summary>
public static class AdminEndpoints
{
    /// <summary>
    /// Extension method that registers all admin routes under 
    /// the /forum.web/admin prefix with the "Admin" policy pre-applied.
    /// </summary>
    /// <param name="app">
    /// The WebApplication built in Program.cs.</param>
    public static void MapAdminEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/forum.web/admin")
            .WithTags("Admin")
            .RequireAuthorization("Admin");
        
        // GET
        // Return all user and their info
        group.MapGet("/users", async (UserManager<ApplicationUser> userManager) =>
        {
            var users = await userManager.Users.ToListAsync();
            var result = new List<object>();

            foreach (var user in users)
            {
                var roles = await userManager.GetRolesAsync(user);
                result.Add(new
                {
                    user.Id,
                    user.UserName,
                    user.Email,
                    user.CreatedAt,
                    user.LastSeen,
                    Roles = roles
                });
            }

            return Results.Ok(result);
        });        
        
        // PUT
        // Gives or removes role from user
        group.MapPut("/users/{id:guid}/role", async (
            Guid id,
            RoleAssignRequest request,
            UserManager<ApplicationUser> userManager) =>
        {
            var user = await userManager.FindByIdAsync(id.ToString());
            if (user is null) return Results.NotFound();

            if (request.Add)
                await userManager.AddToRoleAsync(user, request.RoleName);
            else
                await userManager.RemoveFromRoleAsync(user, request.RoleName);

            return Results.NoContent();
        });

        
        // DELETE
        // Deletes user
        group.MapDelete("/users/{id:guid}", async (
            Guid id,
            UserManager<ApplicationUser> userManager) =>
        {
            var user = await userManager.FindByIdAsync(id.ToString());
            if (user == null)
                return Results.NotFound();

            await userManager.DeleteAsync(user);
            return Results.NoContent();
        });

        // PUT
        // Change status of thread
        group.MapPut("/threads/{id:guid}/status", async (
            Guid id,
            ThreadStatusRequest request,
            ClaimsPrincipal user,
            IMediator mediator) =>
        {
            var thread = await mediator.Send(new GetDiscussionThreadQuery(id));
            if (thread is null) return Results.NotFound();

            var adminId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

            await mediator.Send(new UpdateDiscussionThreadCommand(
                id,
                thread.Title,
                request.Status,
                adminId,
                IsAdmin: true));
            
            return Results.NoContent();
        });
    }
}

/// <summary>
/// DTO that is used by the PUT which allows the adding
/// or removing of a role to a user.
/// </summary>
/// <param name="RoleName"> 
/// The name of the role to add or remove
/// </param>
/// <param name="Add"> 
/// When true (default), the role is added to the user.
/// When false, the role is removed from the user.
/// </param>
public record RoleAssignRequest(string RoleName, bool Add = true);

/// <summary>
/// DTO for the PUT request sent to update the thread status
/// </summary>
/// <param name="Status">
/// Status to be updated
/// </param>
public record ThreadStatusRequest(Status Status);