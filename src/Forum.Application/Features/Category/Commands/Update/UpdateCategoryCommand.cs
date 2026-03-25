using MediatR;

namespace Forum.Application.Features.Category.Commands.Update;

/// <summary>
/// Command to update an existing category's name and description
/// </summary>
public record UpdateCategoryCommand(Guid CategoryId, string Name, string Description) : IRequest;