using MediatR;
using Restaurants.Application.Users.DTO;

namespace Restaurants.Application.Users.Commands.AssignUserToRole;

public class AssignUserToRoleCommand : IRequest<AssignUserToRoleDto>
{
    public int UserId { get; set; }
    public string Role { get; set; }

    public AssignUserToRoleCommand(int userId, string role)
    {
        UserId = userId;
        Role = role;
    }
}