using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Persistence.Configurations;

internal class ReviewRatingConfiguration: IEntityTypeConfiguration<ReviewRating>
{
    public void Configure(EntityTypeBuilder<ReviewRating> builder)
    {
        builder.HasKey(rr => new
        {
            rr.ReviewId, 
            rr.RatingCategoryId 
        });

        builder.Property(rr => rr.Score)
               .HasColumnType("decimal(2,1)");
        
        builder.HasOne(rr => rr.Review)
               .WithMany(review => review.Ratings)
               .HasForeignKey(rr => rr.ReviewId)
               .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(rr => rr.RatingCategory)
               .WithMany()
               .HasForeignKey(rr => rr.RatingCategoryId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}