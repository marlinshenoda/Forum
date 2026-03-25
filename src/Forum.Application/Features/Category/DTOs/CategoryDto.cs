namespace Forum.Application.Features.Category.DTOs;

/// <summary>
/// Data transfer object representing a category
/// </summary>
public record CategoryDto(Guid CategoryId, string Name, string Description);