using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Persistence.Configurations;

internal class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.Property(c => c.Name)
               .HasMaxLength(50)
               .IsUnicode(false);

        builder.Property(c => c.Slug)
               .HasMaxLength(60);
        
        builder.HasIndex(c => c.Slug)
               .IsUnique();
    }
}