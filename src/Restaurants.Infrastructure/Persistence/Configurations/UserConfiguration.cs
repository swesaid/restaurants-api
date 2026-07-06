using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Persistence.Configurations;

internal class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasQueryFilter(u => u.RemovedAt == null);
        
        builder.HasIndex(u => u.NormalizedEmail)
               .IsUnique()
               .HasFilter("[RemovedAt] IS NULL");

        builder.Property(u => u.FirstName)
               .HasMaxLength(100);
        
        builder.Property(u => u.LastName)
               .HasMaxLength(100);
        
        builder.Property(u => u.Country)
               .HasMaxLength(60)
               .IsUnicode(false);
    }
}