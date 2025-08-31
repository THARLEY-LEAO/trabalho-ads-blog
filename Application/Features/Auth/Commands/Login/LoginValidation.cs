using FluentValidation;

namespace Application.Features.Auth.Commands.Login;

public class LoginValidation : AbstractValidator<LoginCommand>
{
    public LoginValidation()
    {
        RuleFor(x => x.Input.Username).NotEmpty();
        RuleFor(x => x.Input.Password).NotEmpty();
    }
}
