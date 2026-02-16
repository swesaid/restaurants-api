using Restaurants.Application.Dishes.DTO;

namespace Restaurants.Application.Restaurants.DTO;

public class RestaurantDetailsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string Category { get; set; } = default!;
    public bool HasDelivery { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactNumber { get; set; }
    public AddressDto? Address { get; set; }
    public int DishesCount { get; set; }
    public IReadOnlyCollection<DishDto> Dishes { get; set; } = new List<DishDto>();
}