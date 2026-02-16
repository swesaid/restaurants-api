namespace Restaurants.API.Models;

public class UpdateRestaurantRequest
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public bool HasDelivery { get; set; }
    
    public int CategoryId { get; set; }
}