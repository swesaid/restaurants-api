using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Restaurants.API.Models.Identity;
using Restaurants.Application.Identity.Commands.RegisterUser;

namespace Restaurants.API.Controllers;

[ApiController]
[Route("api/auth")]

public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public AuthController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    /// <summary>
    /// Registers a new user in the system.
    /// </summary>
    /// <remarks>
    /// Note: If <c>IsOwner</c> is set to <c>true</c>, <c>DateOfBirth</c> is required and the user must be at least 18 years old.
    /// </remarks>
    /// <param name="request">The registration details containing credentials and profile information.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>A status code indicating successful creation or validation errors.</returns>
    /// <response code="200">The user was registered successfully.</response>
    /// <response code="400">Validation failed or the user could not be registered (e.g., email already in use, underage owner).</response>
    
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