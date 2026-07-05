namespace Restaurants.Application.Restaurants.DTO;

public class RestaurantDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Category { get; set; } = default!;
    public bool HasDelivery  { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public decimal AverageRating { get; set; }
    public AddressDto Address { get; set; } = default!;
}
    