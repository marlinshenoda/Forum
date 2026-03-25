using Forum.Application.Exceptions;
using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Category.Commands.Create;

/// <summary>
/// Handles the creation of a new category
/// </summary>
public class CreateCategoryCommandHandler(ICategoryRepository repository) : IRequestHandler<CreateCategoryCommand, Guid>
{
    /// <summary>
    /// Creates a new category if the name is not already taken
    /// </summary>
    /// <param name="cmd">The create category command</param>
    /// <param name="ct">Cancellation token</param>
    public async Task<Guid> Handle(CreateCategoryCommand cmd, CancellationToken ct)
    {
        // Check that no category with the same name already exists
        if (await repository.ExistsByNameAsync(cmd.Name, ct))
        {
            throw new ConflictException($"A category named {cmd.Name} already exists. Please try again");
        }

        var category = new Domain.Entities.Category
        {
            Name = cmd.Name,
            Description = cmd.Description
        };
        
        await repository.AddAsync(category, ct);

        await repository.SaveChangesAsync(ct);

        return category.CategoryId;
    }
}