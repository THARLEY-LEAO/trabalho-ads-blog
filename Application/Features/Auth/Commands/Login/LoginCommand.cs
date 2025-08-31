using Abstractions.InputOutput.Auth;
using Abstractions.Interfaces;
using MediatR;

namespace Application.Features.Auth.Commands.Login;

public record LoginCommand(LoginUserInput Input) : IRequest<IResultOutput<LoginUserOutput>>;
