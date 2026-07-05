namespace Restaurants.Domain.Entities;

public interface ISoftDeletable
{
    DateTimeOffset? RemovedAt { get; set; }
}