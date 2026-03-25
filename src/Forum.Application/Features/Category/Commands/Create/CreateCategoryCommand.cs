using MediatR;

namespace Forum.Application.Features.Category.Commands.Create;

/// <summary>
/// Command to create a new category
/// </summary>
public record CreateCategoryCommand(string Name, string Description) : IRequest<Guid>;

