using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Persistence.Configurations;

internal class RatingCategoryConfiguration : IEntityTypeConfiguration<RatingCategory>
{
    public void Configure(EntityTypeBuilder<RatingCategory> builder)
    {
        builder.Property(rc => rc.Name)
               .HasMaxLength(50)
               .IsUnicode(false);
        
        builder.HasIndex(rc => rc.Name)
               .IsUnique();
    }
}