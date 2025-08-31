using Abstractions.InputOutput.Post;
using Abstractions.Interfaces;
using Application.Resources;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.Features.Posts.Queries.GetAll;

public class GetAllPostsQueryHandler(IPostRepository postRepository,
                                       IValidator<GetAllPostsQuery> validator,
                                       IResultOutput<IEnumerable<PostOutput>> resultOutput,
                                       IMapper mapper) : IRequestHandler<GetAllPostsQuery, IResultOutput<IEnumerable<PostOutput>>>
{
    private readonly IPostRepository _postRepository = postRepository;
    private readonly IValidator<GetAllPostsQuery> _validator = validator;
    private readonly IResultOutput<IEnumerable<PostOutput>> _resultOutput = resultOutput;
    private readonly IMapper _mapper = mapper;

    public async Task<IResultOutput<IEnumerable<PostOutput>>> Handle(GetAllPostsQuery request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken: cancellationToken);
        var posts = await _postRepository.GetAllAsync(cancellationToken);
        var postoutput = _mapper.Map<IEnumerable<PostOutput>>(posts);
        return _resultOutput.OperationOutputSuccess(postoutput, PostResource.SuccessMessage);
    }
}

