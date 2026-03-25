using MediatR;

namespace Forum.Application.Features.Category.Commands.Delete;

/// <summary>
/// Command to delete a category by its ID
/// </summary>
public record DeleteCategoryCommand(Guid CategoryId) : IRequest;