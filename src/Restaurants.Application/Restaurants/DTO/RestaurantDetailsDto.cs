namespace Restaurants.Application.Restaurants.DTO;

public class RestaurantDetailsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string Category { get; set; } = default!;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public bool HasDelivery { get; set; }
    public string? ContactEmail { get; set; }
    public string ContactNumber { get; set; } = default!;
    public AddressDto Address { get; set; } = default!;
    public decimal AverageRating { get; set; }
    public int DishesCount { get; set; }
    public int ReviewsCount { get; set; }
}