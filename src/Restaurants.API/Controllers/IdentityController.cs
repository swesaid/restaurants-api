using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurants.API.Models.User;
using Restaurants.Application.Identity.Commands.RegisterUser;
using Restaurants.Application.Users;
using Restaurants.Application.Users.Commands.UpdateCurrentUser;

namespace Restaurants.API.Controllers;

[ApiController]
[Route("api/identity")]

public class IdentityController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;
    private readonly IUserContext _userContext;

    public IdentityController(IMediator mediator, 
                              IMapper mapper, 
                              IUserContext userContext)
    {
        _mediator = mediator;
        _mapper = mapper;
        _userContext = userContext;
    }

    /// <summary>
    /// Updates the details of the currently authenticated user.
    /// </summary>
    /// <param name="request">The payload containing the updated user details.</param>
    /// <param name="cancellationToken">Token to observe while waiting for the request to complete.</param>
    /// <returns>No content if the update is successful.</returns>
    /// <response code="204">User details were updated successfully.</response>
    /// <response code="400">The request payload is invalid.</response>
    /// <response code="401">The user is not authenticated.</response>
    
    [HttpPatch("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    
    public async Task<IActionResult> UpdateMyDetails(UpdateCurrentUserRequest request, CancellationToken cancellationToken)
    {
        var command = _mapper.Map<UpdateCurrentUserCommand>(request);
        command.UserId = _userContext.UserId!.Value;
        
        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }
    
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]

    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request, CancellationToken cancellationToken)
    {
        var command = _mapper.Map<RegisterUserCommand>(request);
        await _mediator.Send(command, cancellationToken);
        return Ok();
    }
}