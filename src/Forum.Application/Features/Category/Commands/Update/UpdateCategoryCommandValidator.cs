using FluentValidation;

namespace Forum.Application.Features.Category.Commands.Update;

/// <summary>
/// Validates the UpdateCategoryCommand before it is handled
/// </summary>
public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(category => category.Name).NotEmpty().MaximumLength(50);
        
        RuleFor(category => category.CategoryId).NotEmpty();
        
        RuleFor(category => category.Description).NotEmpty(); //TODO Description requirements .MaximumLength(100);
    }
}