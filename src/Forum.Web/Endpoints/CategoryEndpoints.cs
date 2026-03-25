using Forum.Application.Features.Category.Commands.Create;
using Forum.Application.Features.Category.Commands.Delete;
using Forum.Application.Features.Category.Commands.Update;
using Forum.Application.Features.Category.Queries.Get;
using Forum.Application.Features.Category.Queries.List;
using MediatR;

namespace Forum.Web.Endpoints;
/// <summary>
/// Provides extension methods for mapping category-related endpoints to a web application.
/// Includes endpoints for listing, retrieving, creating, updating, and deleting forum categories. Some
/// endpoints require 'Admin' authorization.
/// </summary>
public static class CategoryEndpoints
{
    /// <summary>
    /// Maps endpoints for managing forum categories, including listing, retrieving, creating, updating, 
    /// and deleting categories.
    /// </summary>
    /// <param name="app">The WebApplication to which the category endpoints are added.</param>
    public static void MapCategoryEndpoints(this WebApplication app)
    {
        // Creates a route group so all endpoints share the same prefix and tag.
        // WithTags("Categories") organises them under one section in Swagger UI.
        var group = app.MapGroup("/forum.web/categories").WithTags("Categories");

        // GET
        // Returns a list of all categories.
        // Pulbic - no authentication required.
        group.MapGet("/", async (IMediator mediator) =>
        {
            var categories = await mediator.Send(new ListCategoryQuery());
            return Results.Ok(categories);
        });

        // GET
        // Returns a single category by its GUID primary key.
        // Pulbic - no authentication required.
        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var category = await mediator.Send(new GetCategoryQuery(id));
            return category is not null ? Results.Ok(category) : Results.NotFound();
        });

        // POST
        // Creates a new category.
        // Requires Admin role.
        group.MapPost("/", async (CreateCategoryCommand cmd, IMediator mediator) =>
        {
            var id = await mediator.Send(cmd);
            return Results.Created($"/forum.web/categories/{id}", new { id });
        }).RequireAuthorization("Admin");

        // PUT
        // Updates an existing category's name and/or description.
        // Requires Admin role.
        group.MapPut("/{id:guid}", async (Guid id, UpdateCategoryCommand cmd, IMediator mediator) =>
        {
            if (id != cmd.CategoryId)
            {
                return Results.BadRequest();
            }
            await mediator.Send(cmd);
            return Results.NoContent();
        }).RequireAuthorization("Admin");

        // DELETE
        // Deletes a category by id.
        // Requires Admin role.
        group.MapDelete("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeleteCategoryCommand(id));
            return Results.NoContent();
        }).RequireAuthorization("Admin");
    }
}