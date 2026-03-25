using FluentValidation;

namespace Forum.Application.Features.Post.Commands.Create;

/// <summary>
/// Validates the CreatePostCommand before it is handled
/// </summary>
public class CreatePostCommandValidator : AbstractValidator<CreatePostCommand>
{
    public CreatePostCommandValidator()
    {
        RuleFor(post => post.Content).NotEmpty().MaximumLength(5000);
        
        RuleFor(post => post.ThreadId).NotEmpty();

        RuleFor(post => post.UserId).NotEmpty();
    }
}