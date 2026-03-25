using FluentValidation;

namespace Forum.Application.Features.Post.Commands.Update;

/// <summary>
/// Validates the UpdatePostCommand before it is handled
/// </summary>
public class UpdatePostCommandValidator : AbstractValidator<UpdatePostCommand>
{
    public UpdatePostCommandValidator()
    {
        RuleFor(post => post.PostId).NotEmpty();
        
        RuleFor(post => post.Content).NotEmpty().MaximumLength(5000);
    }
}