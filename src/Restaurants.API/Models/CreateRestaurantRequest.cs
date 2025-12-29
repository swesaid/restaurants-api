using Restaurants.Application.Restaurants.DTO;

namespace Restaurants.API.Models;

public class CreateRestaurantRequest
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string Category { get; set; } = default!;
    public bool HasDelivery  { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactNumber { get; set; }
    public AddressDto? Address { get; set; }   
}