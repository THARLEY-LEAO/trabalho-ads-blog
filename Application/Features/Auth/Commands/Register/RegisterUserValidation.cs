using FluentValidation;

namespace Application.Features.Auth.Commands.Register;

public class RegisterUserValidation : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserValidation()
    {
        RuleFor(x => x.Input.Username).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Input.Password).NotEmpty().MinimumLength(6);
    }
}
