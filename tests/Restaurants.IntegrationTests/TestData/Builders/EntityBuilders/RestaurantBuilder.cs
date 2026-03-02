using Restaurants.Domain.Entities;

namespace Restaurants.IntegrationTests.TestData.Builders.EntityBuilders;

internal class RestaurantBuilder
{
    private readonly Restaurant _restaurant = new()
    {
        Name = "Default Restaurant",
        Description = "Default Description",
        HasDelivery = true,
        Dishes = new List<Dish>()
    };

    internal RestaurantBuilder WithName(string name)
    {
        _restaurant.Name = name;
        return this;
    }

    internal RestaurantBuilder WithDelivery(bool hasDelivery)
    {
        _restaurant.HasDelivery = hasDelivery;
        return this;
    }

    internal RestaurantBuilder WithCategory(Category category)
    {
        _restaurant.Category = category;
        _restaurant.CategoryId = category.Id;
        return this;
    }

    internal RestaurantBuilder WithOwner(User user)
    {
        _restaurant.Owner = user;
        _restaurant.OwnerId = user.Id;
        return this;
    }

    internal RestaurantBuilder WithDishes(int count)
    {
        if (count < 0) throw new ArgumentOutOfRangeException(nameof(count), "Cannot create negative dishes.");
        
        for (int i = 1; i <= count; i++)
        {
            _restaurant.Dishes.Add(new Dish 
            { 
                Name = $"Default Dish {i}", 
                Description = $"Description {i}", 
                Price = i + i,
                KiloCalories = 350
            });
        }
        return this;
    }

    internal Restaurant Build() => _restaurant;
}