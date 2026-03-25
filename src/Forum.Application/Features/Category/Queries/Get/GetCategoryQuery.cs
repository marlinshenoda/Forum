using Forum.Application.Features.Category.DTOs;
using MediatR;

namespace Forum.Application.Features.Category.Queries.Get;

/// <summary>
/// Query to retrieve a single category by its ID
/// </summary>
public record GetCategoryQuery(Guid CategoryId) : IRequest<CategoryDto>;