using Application.AutoMapper;
using Application.Features.Auth.Commands.Register;
using Application.Uteis;
using Abstractions.InputOutput.User;
using Abstractions.Interfaces;
using AutoMapper;
using Domain.Entities;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Test.Features.Auth;

public class RegisterUserCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldRegisterUser_WhenDataIsValid()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<UserProfile>()).CreateMapper();
        var validator = new RegisterUserValidation();
        var businessValidation = new BusinessValidation(new ServiceCollection().BuildServiceProvider());
        var resultOutput = new ResultOutput<RegisterUserOutput>();

        var repoMock = new Mock<IUserRepository>();
        repoMock.Setup(r => r.GetByUsernameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((UserEntity?)null);
        repoMock.Setup(r => r.AddAsync(It.IsAny<UserEntity>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
        var unitOfWorkMock = new Mock<IUnitOfWork>();
        unitOfWorkMock.Setup(u => u.Commit()).ReturnsAsync(true);
        repoMock.SetupGet(r => r.UnitOfWork).Returns(unitOfWorkMock.Object);

        var handler = new RegisterUserCommandHandler(repoMock.Object, businessValidation, resultOutput, validator, mapper);
        var command = new RegisterUserCommand(new RegisterUserInput("john", "password123"));

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.Success);
        repoMock.Verify(r => r.AddAsync(It.IsAny<UserEntity>(), It.IsAny<CancellationToken>()), Times.Once);
        unitOfWorkMock.Verify(u => u.Commit(), Times.Once);
    }
}

