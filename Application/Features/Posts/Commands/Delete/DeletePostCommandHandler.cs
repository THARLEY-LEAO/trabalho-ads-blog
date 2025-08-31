using Abstractions.Interfaces;
using Application.Resources;
using FluentValidation;
using MediatR;

namespace Application.Features.Posts.Commands.Delete;

public class DeletePostCommandHandler(IPostRepository postRepository,
                                       IResultOutput<bool> resultOutput,
                                       IValidator<DeletePostCommand> validator,
                                       IBusinessValidation businessValidation,
                                       IAuthService authService) : IRequestHandler<DeletePostCommand, IResultOutput<bool>>
{
    private readonly IPostRepository _postRepository = postRepository;
    private readonly IValidator<DeletePostCommand> _validator = validator;
    private readonly IBusinessValidation _businessValidation = businessValidation;
    private readonly IAuthService _authService = authService;
    private readonly IResultOutput<bool> _resultOutput = resultOutput;

    public async Task<IResultOutput<bool>> Handle(DeletePostCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken: cancellationToken);
        var post = await _postRepository.GetByIdAsync(request.Id, cancellationToken);
        _businessValidation.ValidateIfNull(post, PostResource.NotFoundMessage);
        _businessValidation.ValidateIfDifferent(post!.AuthorId.ToString(), _authService.GetUserId(), PostResource.UnauthorizedMessage);

        await _postRepository.DeleteAsync(post!, cancellationToken);
        return _resultOutput.OperationOutputSuccess(await _postRepository.UnitOfWork.Commit(), PostResource.SuccessMessage);
    }
}

