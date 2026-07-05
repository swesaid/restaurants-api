namespace Restaurants.Domain.Entities;

public class Review : IEntity, IAuditable, ISoftDeletable
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string? ReviewText { get; set; }
    public decimal OverallRating { get; set; }
    public DateTimeOffset? VisitDate { get; set; }
    
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? RemovedAt { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public int RestaurantId { get; set; }
    public Restaurant? Restaurant { get; set; }
    
    public ICollection<ReviewRating> Ratings { get; set; } = new List<ReviewRating>();
    public ICollection<ReviewReply> Replies { get; set; } = new List<ReviewReply>();
    public ICollection<ReviewLike> Likes { get; set; } = new List<ReviewLike>();
}