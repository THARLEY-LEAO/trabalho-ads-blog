using Abstractions.InputOutput.Post;
using Abstractions.Interfaces;
using Application.AutoMapper;
using Application.Features.Posts.Commands.Delete;
using Application.Uteis;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Test.Features.Posts;

public class DeletePostCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldDeletePost_WhenUserIsAuthor()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<PostProfile>()).CreateMapper();
        var createInput = new CreatePostInput("title", "content");
        var postEntity = mapper.Map<Domain.Entities.PostEntity>(createInput);
        var userId = Guid.NewGuid();
        postEntity.AddAuthorId(userId);

        var repoMock = new Mock<IPostRepository>();
        repoMock.Setup(r => r.GetByIdAsync(postEntity.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(postEntity);
        repoMock.Setup(r => r.DeleteAsync(postEntity, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
        var uowMock = new Mock<IUnitOfWork>();
        uowMock.Setup(u => u.Commit()).ReturnsAsync(true);
        repoMock.SetupGet(r => r.UnitOfWork).Returns(uowMock.Object);

        var authMock = new Mock<IAuthService>();
        authMock.Setup(a => a.GetUserId()).Returns(userId.ToString());

        var validator = new DeletePostValidator();
        var businessValidation = new BusinessValidation(new ServiceCollection().BuildServiceProvider());
        var resultOutput = new ResultOutput<bool>();

        var handler = new DeletePostCommandHandler(repoMock.Object, resultOutput, validator, businessValidation, authMock.Object);

        var command = new DeletePostCommand(postEntity.Id);
        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.Success);
        repoMock.Verify(r => r.DeleteAsync(postEntity, It.IsAny<CancellationToken>()), Times.Once);
        uowMock.Verify(u => u.Commit(), Times.Once);
    }
}

