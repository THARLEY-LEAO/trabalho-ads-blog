using Abstractions.InputOutput.Post;
using Abstractions.Interfaces;
using MediatR;

namespace Application.Features.Posts.Commands.Delete;

public record DeletePostCommand(Guid Id) : IRequest<IResultOutput<bool>>;

