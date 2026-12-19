using FluentValidation;
using ZenBlog.Application.Features.Socials.Commands;

namespace ZenBlog.Application.Features.Socials.Validators;

public class CreateSocialValidator : AbstractValidator<CreateSocialCommand>
{
    public CreateSocialValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .Length(2, 50).WithMessage("Title must be between 2 and 50 characters.");

        RuleFor(x => x.Url)
            .NotEmpty().WithMessage("URL is required.")
            .Must(url => Uri.IsWellFormedUriString(url, UriKind.Absolute)).WithMessage("Invalid URL format.");

        RuleFor(x => x.Icon)
            .NotEmpty().WithMessage("Icon is required.")
            .Length(2, 100).WithMessage("Icon must be between 2 and 100 characters.");
    }
}
