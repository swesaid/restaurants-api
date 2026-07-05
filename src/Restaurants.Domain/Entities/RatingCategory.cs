namespace Restaurants.Domain.Entities;

public class RatingCategory : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
}