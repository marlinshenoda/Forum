using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Category.Commands.Delete;

/// <summary>
/// Handles the deletion of a category
/// </summary>
public class DeleteCategoryCommandHandler(ICategoryRepository repository) : IRequestHandler<DeleteCategoryCommand>
{
    /// <summary>
    /// Deletes the category with the specified ID
    /// </summary>
    /// <param name="cmd">The delete category command</param>
    /// <param name="ct">Cancellation token</param>
    public async Task Handle(DeleteCategoryCommand cmd, CancellationToken ct)
    {
        var category = await repository.GetByIdAsync(cmd.CategoryId, ct);
        
        if (category == null)
            throw new KeyNotFoundException($"Category with id {cmd.CategoryId} does not exist.");
        
        repository.Remove(category);
        
        await repository.SaveChangesAsync(ct);
    }
}