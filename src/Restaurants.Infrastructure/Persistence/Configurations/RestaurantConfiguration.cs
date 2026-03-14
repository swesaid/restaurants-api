using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Persistence.Configurations;

internal class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.HasQueryFilter(r => r.RemovedAt == null);

        builder.Property(r => r.Name)
               .HasMaxLength(100);
        
        builder.Property(r => r.Description)
               .HasMaxLength(500);

        builder.Property(r => r.ContactEmail)
               .HasMaxLength(256);
        
        builder.Property(r => r.ContactNumber)
               .HasMaxLength(30);
        
        builder.Property(r => r.Latitude).HasColumnType("decimal(9,6)");
        builder.Property(r => r.Longitude).HasColumnType("decimal(9,6)");
        
        builder.HasIndex(r => r.ContactEmail)
               .IsUnique();
        
        builder.OwnsOne(r => r.Address, a =>
        {
               a.Property(p => p.City).HasColumnName("Address_City").HasMaxLength(150);
               a.Property(p => p.Street).HasColumnName("Address_Street").HasMaxLength(255);
               a.Property(p => p.PostalCode).HasColumnName("Address_PostalCode").HasMaxLength(24);
               
               a.Property(p => p.Country).HasColumnName("Address_Country")
                                         .HasMaxLength(60)
                                         .IsUnicode(false);
        });

        builder.HasOne(r => r.Owner)
               .WithMany(u => u.OwnedRestaurants)
               .HasForeignKey(r => r.OwnerId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.Category)
               .WithMany(c => c.Restaurants)
               .HasForeignKey(r => r.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}