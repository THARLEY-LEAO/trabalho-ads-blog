using Abstractions.InputOutput.Post;
using Abstractions.Interfaces;
using MediatR;

namespace Application.Features.Posts.Commands.Create;

public record CreatePostCommand(CreatePostInput Input) : IRequest<IResultOutput<PostOutput>>;

