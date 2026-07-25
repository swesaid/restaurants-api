using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurants.API.Models.User;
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
    
    /// <summary>
    /// Assigns a new role to a specific user.
    /// </summary>
    /// <remarks>
    /// This operation is restricted to users with the <b>Admin</b> role.
    /// </remarks>
    /// <param name="userId">The unique identifier of the user to update.</param>
    /// <param name="request">The request object containing the role name to assign.</param>
    /// <param name="cancellationToken">The cancellation token to cancel the operation.</param>
    /// <returns>A status 200 OK if the role was successfully assigned.</returns>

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
    
    /// <summary>
    /// Removes a role from a specific user.
    /// </summary>
    /// <remarks>
    /// This operation is restricted to users with the <b>Admin</b> role.
    /// </remarks>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <param name="roleName">The name of the role to remove (e.g., "Owner", "User").</param>
    /// <param name="cancellationToken">The cancellation token to cancel the operation.</param>
    /// <returns>A status 204 No Content if the removal was successful.</returns>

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