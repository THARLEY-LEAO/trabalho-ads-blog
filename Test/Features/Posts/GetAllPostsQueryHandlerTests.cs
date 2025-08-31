using Abstractions.InputOutput.Post;
using Abstractions.Interfaces;
using Application.AutoMapper;
using Application.Features.Posts.Queries.GetAll;
using Application.Uteis;
using AutoMapper;
using Moq;

namespace Test.Features.Posts;

public class GetAllPostsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnAllPosts()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<PostProfile>()).CreateMapper();
        var validator = new GetAllPostValidator();
        var resultOutput = new ResultOutput<IEnumerable<PostOutput>>();

        var posts = new List<Domain.Entities.PostEntity>
        {
            mapper.Map<Domain.Entities.PostEntity>(new CreatePostInput("t1", "c1")),
            mapper.Map<Domain.Entities.PostEntity>(new CreatePostInput("t2", "c2"))
        };

        var repoMock = new Mock<IPostRepository>();
        repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(posts);

        var handler = new GetAllPostsQueryHandler(repoMock.Object, validator, resultOutput, mapper);
        var result = await handler.Handle(new GetAllPostsQuery(), CancellationToken.None);

        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
    }
}

