namespace Restaurants.Domain.Entities;

public class ReviewReply : IEntity, IAuditable, ISoftDeletable
{
    public int Id { get; set; }
    public string ReplyText { get; set; } = default!;
    
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? RemovedAt { get; set; }
    
    public int ReviewId { get; set; }
    public Review? Review { get; set; }
    
    public int UserId { get; set; }
    public User? User { get; set; }

    public int? ParentReplyId { get; set; }
    public ReviewReply? ParentReply { get; set; }
}