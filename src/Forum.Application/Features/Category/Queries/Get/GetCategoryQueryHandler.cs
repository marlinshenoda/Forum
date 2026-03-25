using Forum.Application.Features.Category.DTOs;
using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Category.Queries.Get;

/// <summary>
/// Handles fetching a single category by its ID
/// </summary>
public class GetCategoryQueryHandler(ICategoryRepository repository) : IRequestHandler<GetCategoryQuery, CategoryDto?>
{
    /// <summary>
    /// Returns the category with the specified ID, or null if not found
    /// </summary>
    /// <param name="request">The get category query</param>
    /// <param name="ct">Cancellation token</param>
    public async Task<CategoryDto?> Handle(GetCategoryQuery request, CancellationToken ct)
    {
        var category = await repository.GetByIdAsync(request.CategoryId, ct);
        
        if (category ==  null)
            return null;
        
        return new CategoryDto(category.CategoryId, category.Name, category.Description);
    }
}