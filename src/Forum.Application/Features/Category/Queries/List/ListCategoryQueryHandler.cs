using Forum.Application.Features.Category.DTOs;
using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Category.Queries.List;

/// <summary>
/// Handles fetching all categories
/// </summary>
public class ListCategoryQueryHandler(ICategoryRepository repository) : IRequestHandler<ListCategoryQuery, List<CategoryDto>>
{
    /// <summary>
    /// Returns all categories mapped to DTOs
    /// </summary>
    /// <param name="request">The list category query</param>
    /// <param name="ct">Cancellation token</param>
    public async Task<List<CategoryDto>> Handle(ListCategoryQuery request, CancellationToken ct)
    {
        var categories = await repository.GetAllAsync(ct);
        
        return categories
            .Select(category => new CategoryDto(category.CategoryId, category.Name, category.Description))
            .ToList();
    }
}