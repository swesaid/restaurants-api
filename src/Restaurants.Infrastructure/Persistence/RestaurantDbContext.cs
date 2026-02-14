using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;

namespace Restaurants.Infrastructure.Persistence;

internal class RestaurantDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) 
        : base(options)
    {
        
    }
    
    internal DbSet<Restaurant> Restaurants { get; set; }
    internal DbSet<Dish> Dishes { get; set;  }
    internal DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        builder.Entity<Restaurant>()
                    .OwnsOne(x => x.Address);

        builder.Entity<Restaurant>()
                    .HasOne(r => r.Owner)
                    .WithMany(u => u.OwnedRestaurants)
                    .HasForeignKey(r => r.OwnerId)
                    .OnDelete(DeleteBehavior.Cascade);
        
        builder.Entity<Restaurant>()
                    .HasOne(r => r.Category)
                    .WithMany(c => c.Restaurants)
                    .HasForeignKey(r => r.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
        
        builder.Entity<Dish>()
                    .HasOne(d => d.Restaurant)
                    .WithMany(r => r.Dishes)
                    .HasForeignKey(x => x.RestaurantId)
                    .OnDelete(DeleteBehavior.Cascade);
    }
}