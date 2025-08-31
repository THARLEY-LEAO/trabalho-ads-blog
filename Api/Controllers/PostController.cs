using Abstractions.InputOutput.Core;
using Abstractions.InputOutput.Post;
using Abstractions.Interfaces;
using Application.Features.Posts.Commands.Create;
using Application.Features.Posts.Commands.Delete;
using Application.Features.Posts.Commands.Update;
using Application.Features.Posts.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class PostController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [AllowAnonymous]
    [EndpointName("GetAll")]
    [ProducesResponseType(typeof(ErrorMessageOutput), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(UnauthorizedResult), StatusCodes.Status401Unauthorized)]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PostOutput>>> GetAll(CancellationToken cancellationToken)
       => Ok(await _mediator.Send(new GetAllPostsQuery(), cancellationToken));

    [EndpointName("Create")]
    [ProducesResponseType(typeof(ErrorMessageOutput), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
    [HttpPost]
    public async Task<ActionResult<PostOutput>> Create(CreatePostInput input, CancellationToken cancellationToken)
       => Ok(await _mediator.Send(new CreatePostCommand(input), cancellationToken));

    [EndpointName("Update")]
    [ProducesResponseType(typeof(ErrorMessageOutput), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(UnauthorizedResult), StatusCodes.Status401Unauthorized)]
    [HttpPut]
    public async Task<ActionResult<PostOutput>> Update(UpdatePostInput input, CancellationToken cancellationToken)
       => Ok(await _mediator.Send(new UpdatePostCommand(input), cancellationToken));

    [EndpointName("Delete")]
    [ProducesResponseType(typeof(ErrorMessageOutput), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(UnauthorizedResult), StatusCodes.Status401Unauthorized)]
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<IResultOutput<bool>>> Delete(Guid id, CancellationToken cancellationToken)
       => Ok(await _mediator.Send(new DeletePostCommand(id), cancellationToken));
}

