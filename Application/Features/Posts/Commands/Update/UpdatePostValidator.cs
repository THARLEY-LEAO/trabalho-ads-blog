using FluentValidation;


namespace Application.Features.Posts.Commands.Update;

public class UpdatePostValidator : AbstractValidator<UpdatePostCommand>
{
    public UpdatePostValidator()
    {
        RuleFor(x => x.Input.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(150).WithMessage("Title must not exceed 150 characters.");

        RuleFor(x => x.Input.Content)
            .NotEmpty().WithMessage("Content is required.");

        RuleFor(x => x.Input.Id)
            .NotEmpty().WithMessage("AuthorId is required.")
            .NotEqual(Guid.Empty).WithMessage("AuthorId must be a valid GUID.");
    }
}
