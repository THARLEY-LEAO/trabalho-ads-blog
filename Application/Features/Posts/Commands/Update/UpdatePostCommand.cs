using Abstractions.InputOutput.Post;
using Abstractions.Interfaces;
using MediatR;

namespace Application.Features.Posts.Commands.Update;

public record UpdatePostCommand(UpdatePostInput Input) : IRequest<IResultOutput<PostOutput>>;

