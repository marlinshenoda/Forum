using Forum.Application.Features.Category.DTOs;
using MediatR;

namespace Forum.Application.Features.Category.Queries.List;

/// <summary>
/// Query to retrieve all categories
/// </summary>
public record ListCategoryQuery : IRequest<List<CategoryDto>>;