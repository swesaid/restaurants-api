using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurants.API.Models;
using Restaurants.Application.Users.Commands.AssignUserToRole;
using Restaurants.Application.Users.Commands.RemoveUserFromRole;
using Restaurants.Domain.Constants;

namespace Restaurants.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = Roles.Admin)]

public class UserController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("{userId:int}/roles")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]

    public async Task<IActionResult> AssignUserToRole([FromRoute] int userId, 
                                                      [FromBody]  AssignUserToRoleRequest request,
                                                                  CancellationToken cancellationToken)
    {
        var command = new AssignUserToRoleCommand(userId, request.Role);
        var roles = await _mediator.Send(command, cancellationToken);
        
        return Ok(roles);
    }

    [HttpDelete("{userId:int}/roles/{roleName}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    
    public async Task<IActionResult> DeleteUserFromRole([FromRoute] int userId, 
                                                        [FromRoute] string roleName, 
                                                                    CancellationToken cancellationToken)
    {
        await _mediator.Send(new RemoveUserFromRoleCommand(userId, roleName), cancellationToken);
        return NoContent();
    }
}