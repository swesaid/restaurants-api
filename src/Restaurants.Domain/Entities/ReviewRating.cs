namespace Restaurants.Domain.Entities;

public class ReviewRating
{
    public decimal Score { get; set; }

    public int ReviewId { get; set; }
    public Review? Review { get; set; }

    public int RatingCategoryId { get; set; }
    public RatingCategory? RatingCategory { get; set; }
}