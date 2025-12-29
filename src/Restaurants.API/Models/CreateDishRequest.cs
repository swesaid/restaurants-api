namespace Restaurants.API.Models;

public class CreateDishRequest
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal Price { get; set; }  
    public int? KiloCalories { get; set; }
}