using Abstractions.InputOutput.User;
using Abstractions.Interfaces;
using MediatR;

namespace Application.Features.Auth.Commands.Register;

public record RegisterUserCommand(RegisterUserInput Input) : IRequest<IResultOutput<RegisterUserOutput>>;
