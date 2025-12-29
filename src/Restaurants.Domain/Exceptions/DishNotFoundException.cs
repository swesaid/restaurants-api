using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Exceptions;

public class DishNotFoundException : EntityNotFoundException
{
    public DishNotFoundException()
    {
        
    }

    public DishNotFoundException(string message) 
        : base(message)
    {
        
    }

    public DishNotFoundException(string message, Exception inner) 
        : base(message, inner)
    {

    }
    
    public DishNotFoundException(int id)
        : base(nameof(Dish), id)
    {
        
    }
    
    public DishNotFoundException(int id, Exception inner)
        : base(nameof(Dish), id, inner)
    {
        
    }

    public DishNotFoundException(int restaurantId, int dishId)
        : base($"No {nameof(Dish)} with id = {dishId} and {nameof(Restaurant)} id = {restaurantId} was found")
    {
        
    }
    
    public DishNotFoundException(int restaurantId, int dishId, Exception inner)
        : base($"No {nameof(Dish)} with id = {dishId} and {nameof(Restaurant)} id = {restaurantId} was found", inner)
    {
        
    }
}