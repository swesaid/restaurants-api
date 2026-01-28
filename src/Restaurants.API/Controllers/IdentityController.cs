using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurants.API.Models;
using Restaurants.Application.Users.Commands.UpdateCurrentUser;

namespace Restaurants.API.Controllers;

[ApiController]
[Route("api/identity")]

public class IdentityController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public IdentityController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpPatch("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    
    public async Task<IActionResult> UpdateMyDetails(UpdateCurrentUserRequest request)
    {
        var command = _mapper.Map<UpdateCurrentUserCommand>(request);
        
        await _mediator.Send(command);
        return NoContent();
    }
}