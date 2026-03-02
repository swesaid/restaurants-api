using Restaurants.Domain.Entities;

namespace Restaurants.IntegrationTests.TestData.Builders.EntityBuilders;

internal class DishBuilder
{
    private readonly Dish _dish = new Dish
    {
        Name = "Default Dish",
        Description = "Default Description",
        Price = 10m,
    };

    internal DishBuilder WithName(string name)
    {
        _dish.Name = name;
        return this;
    }

    internal DishBuilder WithDescription(string description)
    {
        _dish.Description = description;
        return this;
    }

    internal DishBuilder WithPrice(decimal price)
    {
        _dish.Price = price;
        return this;
    }

    internal DishBuilder WithKiloCalories(int kiloCalories)
    {
        _dish.KiloCalories = kiloCalories;
        return this;
    }

    internal DishBuilder WithRestaurantId(int restaurantId)
    {
        _dish.RestaurantId = restaurantId;
        return this;
    }
    
    internal Dish Build() => _dish;
}