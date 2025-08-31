using Abstractions.InputOutput.User;
using Abstractions.Interfaces;
using Application.Resources;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using FluentValidation;
using MediatR;

namespace Application.Features.Auth.Commands.Register;

public class RegisterUserCommandHandler(IUserRepository userRepository,
                                        IBusinessValidation businessValidation,
                                        IResultOutput<RegisterUserOutput> resultOutput,
                                        IValidator<RegisterUserCommand> validator,
                                        IMapper mapper) : IRequestHandler<RegisterUserCommand, IResultOutput<RegisterUserOutput>>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IBusinessValidation _businessValidation = businessValidation;
    private readonly IResultOutput<RegisterUserOutput> _resultOutput = resultOutput;
    private readonly IValidator<RegisterUserCommand> _validator = validator;
    private readonly IMapper _mapper = mapper;
    public async Task<IResultOutput<RegisterUserOutput>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken: cancellationToken);
        var existing = await _userRepository.GetByUsernameAsync(request.Input.Username, cancellationToken);
        _businessValidation.ValidateIfTrue(existing != null, UserResource.UserAlreadyExists);

        var user = _mapper.Map<UserEntity>(request.Input);

        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.UnitOfWork.Commit();

        return _resultOutput.OperationOutputSuccess(new RegisterUserOutput(user.Id, user.Username), UserResource.SuccessMessage);

    }
}
