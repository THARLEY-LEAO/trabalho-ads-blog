using Abstractions.InputOutput.Auth;
using Abstractions.InputOutput.Core;
using Abstractions.InputOutput.User;
using Application.Features.Auth.Commands.Login;
using Application.Features.Auth.Commands.Register;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [EndpointName("Register")]
    [ProducesResponseType(typeof(ErrorMessageOutput), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(UnauthorizedResult), StatusCodes.Status401Unauthorized)]
    [HttpPost("register")]
    public async Task<ActionResult<RegisterUserOutput>> Register(RegisterUserInput input, CancellationToken cancellationToken)
       =>Ok(await _mediator.Send(new RegisterUserCommand(input), cancellationToken));

    [EndpointName("Login")]
    [ProducesResponseType(typeof(ErrorMessageOutput), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(UnauthorizedResult), StatusCodes.Status401Unauthorized)]
    [HttpPost("login")]
    public async Task<ActionResult<LoginUserOutput>> Login(LoginUserInput input, CancellationToken cancellationToken)
       => Ok(await _mediator.Send(new LoginCommand(input), cancellationToken));
}
