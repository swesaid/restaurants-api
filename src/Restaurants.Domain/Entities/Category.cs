namespace Restaurants.Domain.Entities;

public class Category : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Slug { get; set; } = default!;
    
    public List<Restaurant> Restaurants { get; set; } = new();
}