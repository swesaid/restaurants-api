namespace Restaurants.Application.Categories.DTO;

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Slug { get; set; } = default!;
}