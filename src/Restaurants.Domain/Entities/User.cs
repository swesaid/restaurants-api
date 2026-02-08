using Microsoft.AspNetCore.Identity;

namespace Restaurants.Domain.Entities;

public class User : IdentityUser<int>, IEntity
{
    public DateOnly? DateOfBirth { get; set; }
    public string? Country { get; set; }
    
    public IList<Restaurant> OwnedRestaurants { get; set; } = new List<Restaurant>();
}