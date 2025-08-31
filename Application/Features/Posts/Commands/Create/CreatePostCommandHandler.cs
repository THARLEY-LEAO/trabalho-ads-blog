using Abstractions.InputOutput.Post;
using Abstractions.Interfaces;
using Application.Resources;
using AutoMapper;
using Domain.Constants;
using Domain.Entities;
using FluentValidation;
using Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace Application.Features.Posts.Commands.Create;

public class CreatePostCommandHandlerr(IPostRepository postRepository,
                                       IHubContext<SignalRHubService> hubContext,
                                       IValidator<CreatePostCommand> validator,
                                       IResultOutput<PostOutput> resultOutput,
                                       IMapper mapper,
                                       IAuthService authService) : IRequestHandler<CreatePostCommand, IResultOutput<PostOutput>>
{
    private readonly IPostRepository _postRepository = postRepository;
    private readonly IHubContext<SignalRHubService> _hubContext = hubContext;
    private readonly IValidator<CreatePostCommand> _validator = validator;
    private readonly IResultOutput<PostOutput> _resultOutput = resultOutput;
    private readonly IMapper _mapper = mapper;
    private readonly IAuthService _authService = authService;

    public async Task<IResultOutput<PostOutput>> Handle(CreatePostCommand request, CancellationToken cancellationToken)
    {
        var userId = _authService.GetUserId();
        await _validator.ValidateAndThrowAsync(request, cancellationToken: cancellationToken);
        var postEntity = _mapper.Map<PostEntity>(request.Input);
        postEntity.AddAuthorId(Guid.Parse(userId));
        await _postRepository.AddAsync(postEntity, cancellationToken);
        await _postRepository.UnitOfWork.Commit();

        await _hubContext.Clients.All.SendAsync(DefaultConstants.WsKey, new 
        { 
            UserName = _authService.GetUserName(), 
            postEntity.Title 
        }, cancellationToken: cancellationToken);

        var postOutput = _mapper.Map<PostOutput>(postEntity);
        return _resultOutput.OperationOutputSuccess(postOutput, PostResource.SuccessMessage);
    }
}

