namespace Restaurants.Domain.Entities;

public class Restaurant : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public bool HasDelivery { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactNumber { get; set; }
    public Address? Address { get; set; }
    public List<Dish> Dishes { get; set; } = new();
    
    public int OwnerId { get; set; }
    public User? Owner { get; set; }
    
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}