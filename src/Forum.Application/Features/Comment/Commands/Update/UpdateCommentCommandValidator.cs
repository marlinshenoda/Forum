using FluentValidation;

namespace Forum.Application.Features.Comment.Commands.Update;

/// <summary>
/// Validates the UpdateCommentCommand before it is handled
/// </summary>
public class UpdateCommentCommandValidator : AbstractValidator<UpdateCommentCommand>
{
    public UpdateCommentCommandValidator()
    {
        RuleFor(comment => comment.Content).NotEmpty(); //TODO rewuirements max length
        
        RuleFor(comment => comment.CommentId).NotEmpty();
    }
}