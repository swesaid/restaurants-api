using Restaurants.Application.Dishes.DTO;

namespace Restaurants.Application.Restaurants.DTO;

public class RestaurantDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string Category { get; set; } = default!;
    public bool HasDelivery  { get; set; }
    public AddressDto? Address { get; set; }
    public IList<DishDto> Dishes { get; set; } = new List<DishDto>();
}
    