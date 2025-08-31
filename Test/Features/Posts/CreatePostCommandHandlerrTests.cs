using Abstractions.InputOutput.Post;
using Abstractions.Interfaces;
using Application.AutoMapper;
using Application.Features.Posts.Commands.Create;
using Application.Uteis;
using AutoMapper;
using Infrastructure.Services;
using Microsoft.AspNetCore.SignalR;
using Moq;

namespace Test.Features.Posts;

public class CreatePostCommandHandlerrTests
{
    [Fact]
    public async Task Handle_ShouldCreatePost_WhenRequestIsValid()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<PostProfile>()).CreateMapper();
        var validator = new CreatePostValidator();
        var resultOutput = new ResultOutput<PostOutput>();
        var input = new CreatePostInput("title", "content");
        var postEntity = mapper.Map<Domain.Entities.PostEntity>(input);

        var authMock = new Mock<IAuthService>();
        var userId = Guid.NewGuid().ToString();
        authMock.Setup(a => a.GetUserId()).Returns(userId);

        var repoMock = new Mock<IPostRepository>();
        repoMock.Setup(r => r.AddAsync(postEntity, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
        var uowMock = new Mock<IUnitOfWork>();
        uowMock.Setup(u => u.Commit()).ReturnsAsync(true);
        repoMock.SetupGet(r => r.UnitOfWork).Returns(uowMock.Object);

        var hubContextMock = new Mock<IHubContext<SignalRHubService>>();
        var clientsMock = new Mock<IHubClients>();
        var clientProxyMock = new Mock<IClientProxy>();
        hubContextMock.SetupGet(h => h.Clients).Returns(clientsMock.Object);
        clientsMock.SetupGet(c => c.All).Returns(clientProxyMock.Object);
        clientProxyMock.Setup(c => c.SendCoreAsync(It.IsAny<string>(), It.IsAny<object[]>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new CreatePostCommandHandlerr(repoMock.Object, hubContextMock.Object, validator, resultOutput, mapper, authMock.Object);

        var command = new CreatePostCommand(input);
        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.Success);
        repoMock.Verify(r => r.AddAsync(It.IsAny<Domain.Entities.PostEntity>(), It.IsAny<CancellationToken>()), Times.Once);
        uowMock.Verify(u => u.Commit(), Times.Once);
        clientProxyMock.Verify(c => c.SendCoreAsync(It.IsAny<string>(), It.IsAny<object[]>(), It.IsAny<CancellationToken>()), Times.Once );
    }
}

