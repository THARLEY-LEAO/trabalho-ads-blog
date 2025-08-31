using FluentValidation;


namespace Application.Features.Posts.Commands.Create;

public class CreatePostValidator : AbstractValidator<CreatePostCommand>
{
    public CreatePostValidator()
    {
        RuleFor(x => x.Input.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(150).WithMessage("Title must not exceed 150 characters.");

        RuleFor(x => x.Input.Content)
            .NotEmpty().WithMessage("Content is required.");

    }
}
