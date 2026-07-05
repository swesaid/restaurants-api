using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Persistence.Configurations;

internal class DishConfiguration : IEntityTypeConfiguration<Dish>
{
    public void Configure(EntityTypeBuilder<Dish> builder)
    {
        builder.HasQueryFilter(d => d.RemovedAt == null);

        builder.Property(d => d.Name)
               .HasMaxLength(150);
        
        builder.Property(d => d.Description)
               .HasMaxLength(300);

        builder.Property(d => d.Price)
               .HasColumnType("decimal(10,2)");

        builder.HasOne(d => d.Restaurant)
               .WithMany(r => r.Dishes)
               .HasForeignKey(d => d.RestaurantId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}