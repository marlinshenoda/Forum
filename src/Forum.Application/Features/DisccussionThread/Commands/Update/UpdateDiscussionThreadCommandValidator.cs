using FluentValidation;

namespace Forum.Application.Features.DisccussionThread.Commands.Update;

/// <summary>
/// Validates the UpdateDiscussionThreadCommand before it is handled
/// </summary>
public class UpdateDiscussionThreadCommandValidator : AbstractValidator<UpdateDiscussionThreadCommand>
{
    public UpdateDiscussionThreadCommandValidator()
    {
        RuleFor(thread => thread.ThreadId).NotEmpty();
        
        RuleFor(thread => thread.Title).NotEmpty().MaximumLength(150);
    }
}