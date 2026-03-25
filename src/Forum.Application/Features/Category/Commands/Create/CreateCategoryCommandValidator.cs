using FluentValidation;

namespace Forum.Application.Features.Category.Commands.Create;

/// <summary>
/// Validates the CreateCategoryCommand before it is handled
/// </summary>
public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(category => category.Name)
            .NotNull()
            .NotEmpty()
            .MaximumLength(50);            

        RuleFor(x => x.Description);
    }
}