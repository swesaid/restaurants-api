namespace Restaurants.Application.Users.DTO;

public class AssignUserToRoleDto
{
    public string Email { get; set; }
    public IEnumerable<string> Roles { get; set; }
    
    public AssignUserToRoleDto(string email, IEnumerable<string> roles)
    {
        Email = email;
        Roles = roles;
    }
}