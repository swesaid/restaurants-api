using Microsoft.AspNetCore.Identity;

namespace Restaurants.Domain.Entities;

public class User : IdentityUser<int>, IEntity, IAuditable, ISoftDeletable
{
    public DateOnly? DateOfBirth { get; set; }
    public string? Country { get; set; }
    
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? RemovedAt { get; set; }
    
    public IList<Restaurant> OwnedRestaurants { get; set; } = new List<Restaurant>();
}