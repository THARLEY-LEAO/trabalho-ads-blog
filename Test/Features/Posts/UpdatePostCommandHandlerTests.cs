using Abstractions.InputOutput.Post;
using Abstractions.Interfaces;
using Application.AutoMapper;
using Application.Features.Posts.Commands.Update;
using Application.Uteis;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Test.Features.Posts;

public class UpdatePostCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldUpdatePost_WhenUserIsAuthor()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<PostProfile>()).CreateMapper();
        var createInput = new CreatePostInput("title", "content");
        var postEntity = mapper.Map<Domain.Entities.PostEntity>(createInput);
        var userId = Guid.NewGuid();
        postEntity.AddAuthorId(userId);

        var repoMock = new Mock<IPostRepository>();
        repoMock.Setup(r => r.GetByIdAsync(postEntity.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(postEntity);
        var uowMock = new Mock<IUnitOfWork>();
        uowMock.Setup(u => u.Commit()).ReturnsAsync(true);
        repoMock.SetupGet(r => r.UnitOfWork).Returns(uowMock.Object);

        var authMock = new Mock<IAuthService>();
        authMock.Setup(a => a.GetUserId()).Returns(userId.ToString());

        var validator = new UpdatePostValidator();
        var businessValidation = new BusinessValidation(new ServiceCollection().BuildServiceProvider());
        var resultOutput = new ResultOutput<PostOutput>();

        var handler = new UpdatePostCommandHandler(repoMock.Object, validator, resultOutput, mapper, businessValidation, authMock.Object);

        var updateInput = new UpdatePostInput(postEntity.Id, "new title", "new content");
        var command = new UpdatePostCommand(updateInput);
        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.Success);
        Assert.Equal("new title", result.Data.Title);
        uowMock.Verify(u => u.Commit(), Times.Once);
    }
}

