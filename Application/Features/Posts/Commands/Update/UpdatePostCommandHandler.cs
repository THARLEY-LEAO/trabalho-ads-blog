using Abstractions.InputOutput.Post;
using Abstractions.Interfaces;
using Application.Resources;
using Application.Services;
using Application.Uteis;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Application.Features.Posts.Commands.Update;

public class UpdatePostCommandHandler(IPostRepository postRepository,
                                       IValidator<UpdatePostCommand> validator,
                                       IResultOutput<PostOutput> resultOutput,
                                       IMapper mapper,
                                       IBusinessValidation businessValidation,
                                       IAuthService authService) : IRequestHandler<UpdatePostCommand, IResultOutput<PostOutput>>
{
    private readonly IPostRepository _postRepository = postRepository;
    private readonly IValidator<UpdatePostCommand> _validator = validator;
    private readonly IResultOutput<PostOutput> _resultOutput = resultOutput;
    private readonly IMapper _mapper = mapper;
    private readonly IBusinessValidation _businessValidation = businessValidation;
    private readonly IAuthService _authService = authService;
    public async Task<IResultOutput<PostOutput>> Handle(UpdatePostCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken: cancellationToken);
        var postEntity = await _postRepository.GetByIdAsync(request.Input.Id, cancellationToken);
        _businessValidation.ValidateIfNull(postEntity, PostResource.NotFoundMessage);
        _businessValidation.ValidateIfDifferent(postEntity!.AuthorId.ToString(), _authService.GetUserId(), PostResource.UnauthorizedMessage);

        postEntity!.Update(request.Input.Title, request.Input.Content);
        await _postRepository.UnitOfWork.Commit();

        var postOutput = _mapper.Map<PostOutput>(postEntity);

        return _resultOutput.OperationOutputSuccess(postOutput, PostResource.SuccessMessage);
    }
}

