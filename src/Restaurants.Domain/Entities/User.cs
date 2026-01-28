using Microsoft.AspNetCore.Identity;

namespace Restaurants.Domain.Entities;

public class User : IdentityUser<int>
{
    public DateOnly? DateOfBirth { get; set; }
    public string? Country { get; set; }
}