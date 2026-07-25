using System.ComponentModel;

namespace Restaurants.API.Models.Identity;

public class RegisterUserRequest
{
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public DateOnly? DateOfBirth { get; set; }
    public string? Country { get; set; }
    
    [DefaultValue(false)]
    public bool IsOwner { get; set; } = false;
}