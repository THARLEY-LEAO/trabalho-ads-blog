using Abstractions.InputOutput.Post;
using Abstractions.Interfaces;
using MediatR;

namespace Application.Features.Posts.Queries.GetAll;

public record GetAllPostsQuery() : IRequest<IResultOutput<IEnumerable<PostOutput>>>;

