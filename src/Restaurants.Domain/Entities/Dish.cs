namespace Restaurants.Domain.Entities;

public class Dish : IEntity, IAuditable, ISoftDeletable
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal Price { get; set; }  
    public int? KiloCalories { get; set; }
    
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? RemovedAt { get; set; }
    
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = default!;
}