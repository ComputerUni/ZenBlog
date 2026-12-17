using FluentValidation;
using ZenBlog.Application.Features.SubComments.Commands;

namespace ZenBlog.Application.Features.SubComments.Validators;

public class CreateSubCommentValidator : AbstractValidator<CreateSubCommentCommand>
{
    public CreateSubCommentValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().WithMessage("UserId is required.");
        RuleFor(x => x.Body).NotEmpty().WithMessage("Body is required.");
        RuleFor(x => x.CommentId).NotEmpty().WithMessage("CommentId is required.");
    }
}
