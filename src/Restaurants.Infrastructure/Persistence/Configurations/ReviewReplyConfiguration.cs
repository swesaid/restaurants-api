using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Persistence.Configurations;

internal class ReviewReplyConfiguration : IEntityTypeConfiguration<ReviewReply>
{
    public void Configure(EntityTypeBuilder<ReviewReply> builder)
    {
        builder.HasQueryFilter(r => r.RemovedAt == null);

        builder.Property(rr => rr.ReplyText)
               .HasMaxLength(2000);
        
        builder.HasOne(rr => rr.Review)
            .WithMany(r => r.Replies) 
            .HasForeignKey(rr => rr.ReviewId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(rr => rr.ParentReply)
               .WithMany()
               .HasForeignKey(rr => rr.ParentReplyId)
               .OnDelete(DeleteBehavior.Restrict); 
        
        builder.HasOne(rr => rr.User)
               .WithMany()
               .HasForeignKey(rr => rr.UserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}