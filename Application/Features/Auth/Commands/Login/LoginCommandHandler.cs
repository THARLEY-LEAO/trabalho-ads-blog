using Abstractions.InputOutput.Auth;
using Abstractions.Interfaces;
using Application.Resources;
using Domain.Constants;
using Domain.Entities;
using Domain.Extensions;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Application.Features.Auth.Commands.Login;

public class LoginCommandHandler(IValidator<LoginCommand> validator,
                                        IUserRepository userRepository,
                                        IResultOutput<LoginUserOutput> resultOutput,
                                        IBusinessValidation applicationValidatorService,
                                        IConfiguration configuration
                                        ) : IRequestHandler<LoginCommand, IResultOutput<LoginUserOutput>>
{

    private readonly IResultOutput<LoginUserOutput> _resultOutput = resultOutput;
    private readonly IValidator<LoginCommand> _validator = validator;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IBusinessValidation _applicationValidator = applicationValidatorService;
    private readonly IConfiguration _configuration = configuration;

    public async Task<IResultOutput<LoginUserOutput>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken: cancellationToken);
        var userEntity = (await _userRepository.QueryAsync(x => x.Username == request.Input.Username && x.PasswordHash == request.Input.Password.HashPassword())).FirstOrDefault();
        _applicationValidator.ValidateIfNull(userEntity, UserResource.InvalidCredentials);

        var token = CreateJwtTokenForUser(userEntity!);
        _applicationValidator.ValidateIfEmpty(token, UserResource.InvalidCredentials);

        return _resultOutput.OperationOutputSuccess(new LoginUserOutput(userEntity!.Id, token), UserResource.SuccessMessage);
    }

    private string CreateJwtTokenForUser(UserEntity user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = _configuration[DefaultConstants.KeysJwt] ?? string.Empty;
        var keyByte = Encoding.ASCII.GetBytes(key);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
            [
                    new(ClaimTypes.Name, user.Username ?? string.Empty),
                    new(ClaimTypes.Role, user.Role.ToString()),
                    new("Id", user.Id.ToString()),
            ]),
            Expires = DateTime.Now.AddDays(1),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(keyByte), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
