using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Category.Commands.Update;

/// <summary>
/// Handles the update of an existing category
/// </summary>
public class UpdateCategoryCommandHandler(ICategoryRepository repository) : IRequestHandler<UpdateCategoryCommand>
{
    /// <summary>
    /// Updates the name and description of the specified category
    /// </summary>
    /// <param name="cmd">The update category command</param>
    /// <param name="ct">Cancellation token</param>
    public async Task Handle(UpdateCategoryCommand cmd, CancellationToken ct)
    {
        var category = await repository.GetByIdAsync(cmd.CategoryId, ct);
        
        if (category == null)
            throw new KeyNotFoundException($"Category with id {cmd.CategoryId} does not exist.");
        
        category.Name = cmd.Name;
        category.Description = cmd.Description;

        await repository.SaveChangesAsync(ct);
    }
}