using FluentValidation;

namespace Forum.Application.Features.DisccussionThread.Commands.Create;

/// <summary>
/// Validates the CreateDiscussionThreadCommand before it is handled
/// </summary>
public class CreateDiscussionThreadCommandValidator : AbstractValidator<CreateDiscussionThreadCommand>
{
    public CreateDiscussionThreadCommandValidator()
    {
        RuleFor(thread => thread.Title).NotEmpty().MaximumLength(150);

        RuleFor(thread => thread.CategoryId).NotEmpty();
        
        RuleFor(thread => thread.UserId).NotEmpty();
    }
}