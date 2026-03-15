using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Persistence.Configurations;

internal class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasQueryFilter(r => r.RemovedAt == null);
        
        builder.Property(r => r.Title)
               .HasMaxLength(100);

        builder.Property(r => r.ReviewText)
               .HasMaxLength(2000);
        
        builder.Property(r => r.OverallRating)
               .HasColumnType("decimal(2,1)");
              
        builder.HasOne(r => r.Restaurant)
               .WithMany(rest => rest.Reviews)
               .HasForeignKey(r => r.RestaurantId)
               .OnDelete(DeleteBehavior.Cascade); 
               
        builder.HasOne(r => r.User)
               .WithMany()
               .HasForeignKey(r => r.UserId)
               .OnDelete(DeleteBehavior.Restrict); 
    }
}