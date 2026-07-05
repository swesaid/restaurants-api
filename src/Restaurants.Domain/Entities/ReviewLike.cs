namespace Restaurants.Domain.Entities;

public class ReviewLike
{
    public int ReviewId { get; set; }
    public Review? Review { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }
}