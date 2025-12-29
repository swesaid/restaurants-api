using System.Text.Json.Serialization;

namespace Restaurants.API.Models;

public class UpdateDishRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal Price { get; set; }  
    public int? KiloCalories { get; set; }
    
    [JsonIgnore]
    public int RestaurantId { get; set; }
}