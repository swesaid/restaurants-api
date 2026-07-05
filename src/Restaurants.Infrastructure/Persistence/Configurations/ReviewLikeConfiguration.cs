using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Persistence.Configurations;

internal class ReviewLikeConfiguration : IEntityTypeConfiguration<ReviewLike>
{
    public void Configure(EntityTypeBuilder<ReviewLike> builder)
    {
        builder.HasKey(rl => new
        {
            rl.ReviewId,
            rl.UserId
        });
        
        builder.HasOne(rl => rl.Review)
               .WithMany(r => r.Likes)
               .HasForeignKey(rl => rl.ReviewId)
               .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(rl => rl.User)
               .WithMany() 
               .HasForeignKey(rl => rl.UserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}