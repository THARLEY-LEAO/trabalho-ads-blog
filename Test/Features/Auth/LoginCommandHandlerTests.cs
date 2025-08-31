using Abstractions.InputOutput.Auth;
using Abstractions.InputOutput.User;
using Abstractions.Interfaces;
using Application.AutoMapper;
using Application.Features.Auth.Commands.Login;
using Application.Uteis;
using AutoMapper;
using Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System.Linq.Expressions;

namespace Test.Features.Auth;

public class LoginCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnToken_WhenCredentialsAreValid()
    {
        var validator = new LoginValidation();

        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<UserProfile>()).CreateMapper();
        var registerInput = new RegisterUserInput("john", "password123");
        var userEntity = mapper.Map<UserEntity>(registerInput);

        var userRepoMock = new Mock<IUserRepository>();
        userRepoMock
            .Setup(r => r.QueryAsync(It.IsAny<Expression<Func<UserEntity, bool>>>() ))
            .ReturnsAsync(new List<UserEntity> { userEntity }.AsQueryable());

        var businessValidation = new BusinessValidation(new ServiceCollection().BuildServiceProvider());
        var resultOutput = new ResultOutput<LoginUserOutput>();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "Keys:Jwt", "supersecretkeysupersecretkey123456" }
            })
            .Build();

        var handler = new LoginCommandHandler(validator, userRepoMock.Object, resultOutput, businessValidation, configuration);
        var command = new LoginCommand(new LoginUserInput("john", "password123"));

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.False(string.IsNullOrEmpty(result.Data.Token));
    }
}

