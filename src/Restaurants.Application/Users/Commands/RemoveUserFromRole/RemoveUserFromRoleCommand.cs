using MediatR;

namespace Restaurants.Application.Users.Commands.RemoveUserFromRole;

public class RemoveUserFromRoleCommand : IRequest
{
    public int UserId { get; set; }
    public string Role { get; set; }
    
    public RemoveUserFromRoleCommand(int userId, string role)
    {
        UserId = userId;
        Role = role;
    }
}